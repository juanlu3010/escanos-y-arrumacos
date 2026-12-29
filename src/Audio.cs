using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;

namespace Arrumacos
{
    // Todo el sonido se sintetiza aquí: no hay ficheros externos.
    public class Song
    {
        public const int SR = 44100;
        public float[] L, R; public int Len; readonly double spb; readonly int fold;
        static readonly Dictionary<string, float[]> cache = new Dictionary<string, float[]>();
        public Song(double bpm, int beats) { spb = 60 / bpm; Len = (int)(beats * spb * SR); L = new float[Len]; R = new float[Len]; fold = Len; }
        public void Add(double beat, float[] s, double vol, double pan)
        {
            int p = (int)(beat * spb * SR) % fold; float l = (float)(vol * Math.Min(1, 1 - pan)), r = (float)(vol * Math.Min(1, 1 + pan));
            for (int i = 0; i < s.Length; i++) { L[p] += s[i] * l; R[p] += s[i] * r; if (++p >= fold) p = 0; }
        }
        public void Note(string inst, int midi, double beat, double dur, double vol, double pan = 0)
        {
            string k = inst + midi + "_" + (dur * spb).ToString("0.000", CultureInfo.InvariantCulture); float[] s;
            if (!cache.TryGetValue(k, out s)) { s = Synth.Inst(inst, 440 * Math.Pow(2, (midi - 69) / 12.0), dur * spb); cache[k] = s; }
            Add(beat, s, vol, pan);
        }
        public void Drum(string kind, double beat, double vol, double pan = 0)
        {
            float[] s; if (!cache.TryGetValue("d" + kind, out s)) { s = Synth.Drum(kind); cache["d" + kind] = s; }
            Add(beat, s, vol, pan);
        }
        // patrón: un carácter por semicorchea; 'x' golpe, 'o' suave
        public void Pat(string kind, string pat, int bars, double vol, double pan = 0, int from = 0)
        {
            for (int b = from; b < from + bars; b++) for (int i = 0; i < pat.Length; i++) if (pat[i] != '.' && pat[i] != ' ') Drum(kind, b * 4 + i * 4.0 / pat.Length, vol * (pat[i] == 'o' ? 0.5 : 1), pan);
        }
        public static int Midi(string n)
        {
            int b = "C D EF G A B".IndexOf(n[0]); int i = 1; if (n[i] == '#') { b++; i++; } else if (n[i] == 'b') { b--; i++; }
            return b + 12 * (int.Parse(n.Substring(i)) + 1);
        }
        public double Mel(string inst, double start, string notes, double vol, double pan = 0, int tr = 0, double gate = 0.92)
        {
            double t = start;
            foreach (string tok in notes.Split(new[] { ' ', '|' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] p = tok.Split(':'); double d = p.Length > 1 ? double.Parse(p[1], CultureInfo.InvariantCulture) : 1;
                if (p[0] != "-") Note(inst, Midi(p[0]) + tr, t, d * gate, vol, pan); t += d;
            }
            return t;
        }
        public static int[] Chord(string c, int oct)
        {
            int i = 1; if (c.Length > 1 && (c[1] == '#' || c[1] == 'b')) i = 2; int root = Midi(c.Substring(0, i) + oct); string q = c.Substring(i);
            int[] iv = q == "m" ? new[] { 0, 3, 7 } : q == "7" ? new[] { 0, 4, 7, 10 } : q == "m7" ? new[] { 0, 3, 7, 10 } : q == "M7" ? new[] { 0, 4, 7, 11 } : q == "d" ? new[] { 0, 3, 6 } : new[] { 0, 4, 7 };
            int[] r = new int[iv.Length]; for (int k = 0; k < r.Length; k++) r[k] = root + iv[k]; return r;
        }
        public void Strum(string chord, double beat, double dur, double vol, bool up, double pan = 0)
        {
            int[] c = Chord(chord, 3); List<int> v = new List<int>(c); v.Add(c[0] + 12); v.Add(c[1] + 12); if (up) v.Reverse();
            for (int i = 0; i < v.Count; i++) Note("guit", v[i], beat + i * 0.022, dur, vol, pan);
        }
        public void Finish(double gain = 0.85)
        {
            float m = 0.0001f; for (int i = 0; i < Len; i++) { m = Math.Max(m, Math.Max(Math.Abs(L[i]), Math.Abs(R[i]))); }
            float g = (float)(1.5 / m); double n = gain / Math.Tanh(1.5);
            for (int i = 0; i < Len; i++) { L[i] = (float)(Math.Tanh(L[i] * g) * n); R[i] = (float)(Math.Tanh(R[i] * g) * n); }
        }
        public static void ClearCache() { cache.Clear(); }
    }

    public static class Synth
    {
        const int SR = Song.SR; static uint seed = 12345;
        public static double N() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return seed / 2147483648.0 - 1; }
        static double Env(double t, double dur, double a, double rel) { if (t < a) return t / a; if (t < dur) return 1; double k = 1 - (t - dur) / rel; return k > 0 ? k * k : 0; }
        static double Saw(double p) { p -= Math.Floor(p); return 2 * p - 1; }
        static double Pul(double p, double w) { p -= Math.Floor(p); return p < w ? 1 : -1; }
        static double Tri(double p) { p -= Math.Floor(p); return 4 * Math.Abs(p - 0.5) - 1; }
        public static float[] Inst(string kind, double f, double dur)
        {
            double rel = kind == "guit" ? 0.5 : kind == "coro" ? 0.5 : kind == "camp" ? 0.9 : kind == "pad" ? 0.7 : kind == "pizz" ? 0.12 : 0.09;
            if (kind == "pizz") dur = Math.Min(dur, 0.22); if (kind == "camp") dur = 0.15;
            int n = (int)((dur + rel) * SR); float[] o = new float[n]; double lp = 0, lp2 = 0;
            if (kind == "guit" || kind == "pizz")
            {
                int N0 = Math.Max(2, (int)(SR / f)); double[] b = new double[N0]; double z = 0; double m = 0;
                for (int i = 0; i < N0; i++) { z += (N() - z) * 0.62; b[i] = z; m += z; } m /= N0; for (int i = 0; i < N0; i++) b[i] -= m;
                double damp = kind == "pizz" ? 0.984 : 0.9965; int j = 0;
                for (int i = 0; i < n; i++)
                {
                    int j2 = (j + 1) % N0; double v = b[j]; b[j] = (b[j] * 0.52 + b[j2] * 0.48) * damp; j = j2; double t = i / (double)SR;
                    o[i] = (float)(v * 1.5 * Env(t, dur, 0.001, rel) + (kind == "pizz" ? Math.Sin(6.2832 * f * t) * 0.35 * Math.Exp(-t * 16) : 0));
                }
                return o;
            }
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR, p = f * t, v = 0, e = Env(t, dur, 0.008, rel);
                switch (kind)
                {
                    case "lead": { double vib = Math.Sin(t * 34) * 0.0035 * Math.Min(1, t * 4) * f / 34; v = (Pul(p + vib, 0.28) * 0.5 + Tri(p + vib) * 0.4); lp += (v - lp) * 0.34; v = lp * (0.55 + 0.45 * Math.Exp(-t * 5)); break; }
                    case "acor": { v = Pul(p, 0.5) * 0.3 + Pul(p * 1.004, 0.4) * 0.3 + Saw(p * 0.5) * 0.12; lp += (v - lp) * 0.24; v = lp * (0.86 + 0.14 * Math.Sin(t * 36)); break; }
                    case "metal": { v = Saw(p) * 0.4 + Saw(p * 1.006) * 0.33 + Saw(p * 0.995) * 0.33; double k = 0.06 + 0.22 * Math.Min(1, t * 14) * Math.Exp(-t * 1.6); lp += (v - lp) * k; lp2 += (lp - lp2) * 0.5; v = lp2 * 1.4; break; }
                    case "coro": { e = Env(t, dur, 0.16, rel); double q = p + Math.Sin(t * 31) * 0.004 * f / 31; v = Saw(q) * 0.3 + Saw(q * 1.008) * 0.3 + Saw(q * 0.992) * 0.3 + Math.Sin(6.2832 * q * 2) * 0.2; lp += (v - lp) * 0.09; lp2 += (lp - lp2) * 0.3; v = lp2 * 1.6; break; }
                    case "pad": { e = Env(t, dur, 0.25, rel); v = Math.Sin(6.2832 * p) * 0.5 + Math.Sin(6.2832 * p * 2.003) * 0.16 + Tri(p * 1.004) * 0.25; break; }
                    case "bajo": { v = Tri(p) * 0.75 + Math.Sin(6.2832 * p) * 0.5; v *= 0.45 + 0.55 * Math.Exp(-t * 5); break; }
                    case "bajo2": { v = Saw(p) * 0.6 + Pul(p * 0.5, 0.5) * 0.35; lp += (v - lp) * (0.05 + 0.25 * Math.Exp(-t * 16)); v = lp * 1.5; break; }
                    case "camp": { e = Math.Exp(-t * 5); v = Math.Sin(6.2832 * p) * 0.6 + Math.Sin(6.2832 * p * 3.01) * 0.2 * Math.Exp(-t * 9) + Math.Sin(6.2832 * p * 2) * 0.12; break; }
                    case "cenc": { e = Math.Exp(-t * 9); v = Pul(p, 0.5) * 0.4 + Pul(p * 1.482, 0.5) * 0.35; lp += (v - lp) * 0.5; v = lp; break; }
                    default: v = Math.Sin(6.2832 * p); break;
                }
                o[i] = (float)(v * e);
            }
            return o;
        }
        public static float[] Drum(string k)
        {
            double len = k == "taiko" ? 0.7 : k == "plato" ? 1.2 : k == "bombo" ? 0.32 : 0.2; int n = (int)(len * SR); float[] o = new float[n]; double lp = 0, lp2 = 0, ph = 0;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR, v = 0, w = N();
                switch (k)
                {
                    case "bombo": ph += (45 + 120 * Math.Exp(-t * 32)) / SR; v = Math.Sin(6.2832 * ph) * Math.Exp(-t * 11) + w * 0.12 * Math.Exp(-t * 180); break;
                    case "caja": ph += 185.0 / SR; lp += (w - lp) * 0.6; v = lp * 0.8 * Math.Exp(-t * 20) + Math.Sin(6.2832 * ph) * 0.4 * Math.Exp(-t * 26); break;
                    case "hat": lp += (w - lp) * 0.35; v = (w - lp) * 0.6 * Math.Exp(-t * 62); break;
                    case "plato": lp += (w - lp) * 0.3; v = (w - lp) * 0.5 * Math.Exp(-t * 3.6); break;
                    case "palma": lp += (w - lp) * 0.42; lp2 += (lp - lp2) * 0.1; v = (lp - lp2) * (Math.Exp(-t * 46) + (t > 0.012 ? 0.9 * Math.Exp(-(t - 0.012) * 52) : 0)); break;
                    case "cast": v = (Math.Sin(6.2832 * 1900 * t) * 0.5 + Math.Sin(6.2832 * 2750 * t) * 0.3 + w * 0.25) * Math.Exp(-t * 95); break;
                    case "aro": v = (Math.Sin(6.2832 * 820 * t) * 0.6 + w * 0.2) * Math.Exp(-t * 70); break;
                    case "taiko": ph += (52 + 70 * Math.Exp(-t * 20)) / SR; lp += (w - lp) * 0.12; v = Math.Sin(6.2832 * ph) * Math.Exp(-t * 6) + lp * 1.2 * Math.Exp(-t * 24); break;
                }
                o[i] = (float)v;
            }
            return o;
        }
        // Barrido genérico para efectos
        static float[] Fx(double len, Func<double, double> freq, Func<double, double> env, double sq, double noise, double cut)
        {
            int n = (int)(len * SR); float[] o = new float[n]; double ph = 0, lp = 0;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR; ph += freq(t) / SR; double s = Math.Sin(6.2832 * ph); lp += (N() - lp) * cut;
                o[i] = (float)((s * (1 - sq) + Pul(ph, 0.5) * sq * 0.6 + lp * noise) * env(t));
            }
            return o;
        }
        static float[] Seq(string inst, string notes, double unit, double tail = 0.3)
        {
            string[] tk = notes.Split(' '); double tot = 0; foreach (string s in tk) tot += double.Parse(s.Split(':')[1], CultureInfo.InvariantCulture) * unit;
            float[] o = new float[(int)((tot + tail + 1) * SR)]; double t = 0;
            foreach (string s in tk)
            {
                string[] p = s.Split(':'); double d = double.Parse(p[1], CultureInfo.InvariantCulture) * unit;
                foreach (string nn in p[0].Split('+')) if (nn != "-") { float[] w = Inst(inst, 440 * Math.Pow(2, (Song.Midi(nn) - 69) / 12.0), d * 0.9); int st = (int)(t * SR); for (int i = 0; i < w.Length && st + i < o.Length; i++) o[st + i] += w[i] * 0.6f; }
                t += d;
            }
            return o;
        }
        static Func<double, double> X(double k) { return delegate(double t) { return Math.Exp(-t * k); }; }
        public static Dictionary<string, float[]> Effects()
        {
            Dictionary<string, float[]> d = new Dictionary<string, float[]>();
            d["clic"] = Fx(0.09, t => 700 + 1500 * t, X(38), 0.3, 0.1, 0.5);
            d["mueve"] = Fx(0.05, t => 520, X(70), 0.2, 0, 0.5);
            d["blip"] = Fx(0.06, t => 330, t => Math.Sin(Math.Min(1, t / 0.06) * 3.14159) * 0.5, 0.35, 0, 0.5);
            d["disparo"] = Fx(0.1, t => 900 - 4200 * t, X(34), 0.45, 0.15, 0.6);
            d["bala"] = Fx(0.16, t => 420 - 1200 * t, X(20), 0.5, 0.1, 0.4);
            d["golpe"] = Fx(0.09, t => 260 - 900 * t, X(40), 0.3, 0.8, 0.5);
            d["explota"] = Fx(0.38, t => 150 - 260 * t, X(11), 0.2, 1.6, 0.25);
            d["voltereta"] = Fx(0.24, t => 260 + 1500 * t, t => Math.Sin(Math.Min(1, t / 0.24) * 3.14159) * 0.6, 0, 1.4, 0.3);
            d["dano"] = Fx(0.32, t => 330 - 620 * t, X(10), 0.8, 0.5, 0.3);
            d["cura"] = Seq("camp", "E5:1 A5:1 C#6:1", 0.07); d["corazon"] = Seq("camp", "C5:1 E5:1 G5:1 C6:2", 0.08); d["pierdecor"] = Seq("lead", "E4:1 Eb4:1 D4:1 C#4:3", 0.12);
            d["acierto"] = Seq("camp", "G5:1 C6:2", 0.07); d["error"] = Fx(0.32, t => 145, X(8), 0.9, 0.1, 0.2); d["tic"] = Fx(0.05, t => 1500, X(110), 0, 0.2, 0.7);
            d["mejora"] = Seq("lead", "C5:1 E5:1 G5:1 C6:1 G5:1 C6:3", 0.07); d["alerta"] = Seq("metal", "G4+C#5:1 -:0.4 G4+C#5:2", 0.13);
            d["gana"] = Seq("metal", "C5:1 C5:1 C5:1 E5+C5:2 G5+E5:2 C6+G5+E5:6", 0.12, 0.6); d["pierde"] = Seq("metal", "G4:2 F#4:2 F4:2 E4:7", 0.2, 0.6);
            d["sirve"] = Fx(0.42, t => 300 + 900 * t, t => t < 0.36 ? 0.35 : 0.35 * (1 - (t - 0.36) / 0.06), 0, 1.6, 0.2);
            d["cristal"] = Seq("camp", "E6+B6:1", 0.05); d["beso"] = Fx(0.2, t => t < 0.09 ? 500 + 6500 * t : 1500 - 3000 * (t - 0.09), t => t < 0.09 ? t * 9 : Math.Exp(-(t - 0.09) * 34), 0.1, 0.5, 0.7);
            d["apagon"] = Fx(1.5, t => 210 * Math.Exp(-t * 2.2) + 24, t => Math.Exp(-t * 1.9), 0.6, 0.3, 0.1); d["carga"] = Fx(0.7, t => 70 + 260 * t, t => Math.Min(1, t * 3) * (t < 0.6 ? 1 : (0.7 - t) * 10) * 0.8, 0.6, 0.6, 0.1);
            d["onda"] = Fx(0.75, t => 130 - 110 * t, X(4.5), 0.3, 1.6, 0.12); d["especial"] = Seq("coro", "D4+A4+D5:2 F4+C5+F5:2 A4+E5+A5:6", 0.12, 0.7);
            d["paso"] = Fx(0.05, t => 120, X(80), 0, 0.7, 0.2); d["pose"] = Fx(0.5, t => 95 + (t < 0.08 ? 200 * (0.08 - t) * 10 : 0), X(6), 0.5, 0.5, 0.15);
            string[] big = { "mejora", "gana", "alerta", "especial" };
            foreach (string k in new List<string>(d.Keys))
            {
                float m = 0.001f; foreach (float f in d[k]) m = Math.Max(m, Math.Abs(f)); float g = (Array.IndexOf(big, k) >= 0 ? 0.8f : 0.6f) / m; float[] a = d[k]; for (int i = 0; i < a.Length; i++) a[i] *= g;
            }
            return d;
        }
    }

    public static class Musica
    {
        public static readonly string[] Todas = { "titulo", "comedia", "romance", "debate", "baile", "canas", "sigilo", "combate", "jefe", "triste" };
        static void Bajo(Song s, string[] ch, string inst, double vol, double[] beats, bool fifth)
        {
            for (int b = 0; b < ch.Length; b++) { int[] c = Song.Chord(ch[b], 2); for (int i = 0; i < beats.Length; i++) s.Note(inst, fifth && i % 2 == 1 ? c[2] - 12 : c[0], b * 4 + beats[i], 0.8, vol); }
        }
        public static Song Make(string n)
        {
            Song s; string[] ch;
            switch (n)
            {
                case "titulo":
                    s = new Song(118, 64); ch = "Am Am G G F F E E Dm Dm Am Am F E Am E".Split(' ');
                    s.Mel("acor", 0, "E5:1 E5:.5 F5:.5 E5:.5 D5:.5 C5:1 | A4:1 C5:.5 B4:.5 A4:2 | D5:1 D5:.5 E5:.5 D5:.5 C5:.5 B4:1 | G4:1 B4:.5 A4:.5 G4:2 | C5:1 C5:.5 D5:.5 C5:.5 B4:.5 A4:1 | F4:1 A4:.5 G4:.5 F4:2 | E4:.5 F4:.5 G#4:.5 B4:.5 D5:.5 C5:.5 B4:.5 G#4:.5 | E4:1 B4:1 E5:2 | F5:1.5 E5:.5 D5:1 A4:1 | F5:.5 E5:.5 D5:.5 E5:.5 F5:2 | E5:1.5 D5:.5 C5:1 A4:1 | E5:.5 D5:.5 C5:.5 D5:.5 E5:2 | A5:1 G5:.5 F5:.5 E5:.5 F5:.5 G5:1 | E5:1 D5:.5 C5:.5 B4:.5 C5:.5 D5:1 | C5:1 B4:.5 A4:.5 E4:1 A4:1 | B4:.5 C5:.5 B4:.5 G#4:.5 E4:2", 0.42);
                    for (int b = 0; b < 16; b++) { s.Strum(ch[b], b * 4 + 1, 0.5, 0.2, false, 0.3); s.Strum(ch[b], b * 4 + 2.5, 0.3, 0.14, true, 0.3); s.Strum(ch[b], b * 4 + 3, 0.6, 0.2, false, 0.3); }
                    Bajo(s, ch, "bajo", 0.5, new[] { 0, 2.0 }, true); s.Pat("palma", "..x...x...x.x.x.", 16, 0.3, -0.3); s.Pat("cast", "x..xx.x.x..xx.xx", 16, 0.18, 0.4); s.Pat("bombo", "x.......x.......", 16, 0.4); break;
                case "comedia":
                    s = new Song(106, 64); ch = "C Am Dm G C Am F G Am Em F C Dm G C G".Split(' ');
                    s.Mel("pizz", 0, "G4:.5 C5:.5 E5:1 D5:.5 C5:.5 G4:1 | A4:.5 C5:.5 E5:1 C5:1 -:1 | F5:.5 E5:.5 D5:1 A4:.5 D5:.5 F5:1 | E5:.5 D5:.5 B4:1 G4:1 -:1 | G4:.5 C5:.5 E5:1 G5:.5 E5:.5 C5:1 | A4:.5 C5:.5 E5:1 A5:1 -:1 | A5:.5 G5:.5 F5:1 E5:.5 D5:.5 C5:1 | B4:.5 D5:.5 G5:1 G4:1 -:1 | A5:1 E5:.5 E5:.5 C5:1 A4:1 | G5:1 E5:.5 E5:.5 B4:1 G4:1 | F5:.5 A5:.5 C6:1 A5:.5 F5:.5 C5:1 | E5:.5 G5:.5 C6:1 G5:1 -:1 | F5:.5 E5:.5 D5:.5 C5:.5 D5:1 A4:1 | B4:.5 C5:.5 D5:.5 E5:.5 F5:1 D5:1 | E5:.5 D5:.5 C5:1 G4:1 C5:1 | -:1 G4:.5 A4:.5 B4:.5 A4:.5 G4:1", 0.6);
                    for (int b = 0; b < 16; b++) foreach (double q in new[] { 1.0, 3.0 }) foreach (int m in Song.Chord(ch[b], 4)) s.Note("pizz", m, b * 4 + q, 0.3, 0.2, 0.35);
                    Bajo(s, ch, "bajo", 0.42, new[] { 0, 2.0 }, true); s.Pat("aro", "....x.......x.x.", 16, 0.16, -0.4); s.Pat("hat", "x.x.x.x.x.x.x.x.", 16, 0.1, 0.3); break;
                case "romance":
                    s = new Song(78, 64); ch = "FM7 Em7 Dm7 CM7 FM7 G7 CM7 A7 Dm7 G7 Em7 Am7 FM7 Em7 Dm7 G7".Split(' ');
                    for (int b = 0; b < 16; b++) { int[] c = Song.Chord(ch[b], 3); int[] o = { 0, 1, 2, 3, 2, 3, 2, 1 }; for (int i = 0; i < 8; i++) s.Note("guit", c[o[i]] + (i == 5 ? 12 : 0), b * 4 + i * 0.5, 0.9, 0.34, 0.25); foreach (int m in c) s.Note("pad", m + 12, b * 4, 3.8, 0.09, -0.2); }
                    Bajo(s, ch, "bajo", 0.3, new[] { 0, 2.5 }, true);
                    s.Mel("camp", 0, "A5:2 G5:.5 A5:.5 C6:1 | B5:2 G5:2 | A5:1.5 G5:.5 F5:1 D5:1 | E5:3 -:1 | A5:2 G5:.5 A5:.5 C6:1 | D6:1.5 C6:.5 B5:1 G5:1 | C6:3 -:1 | C#6:1 B5:1 A5:1 G5:1 | F5:1.5 A5:.5 C6:2 | B5:1.5 A5:.5 G5:2 | G5:1.5 B5:.5 D6:2 | C6:1.5 B5:.5 A5:2 | A5:1 C6:1 E6:2 | D6:1 B5:1 G5:2 | F5:1 A5:1 D6:1 C6:1 | B5:3 -:1", 0.36); s.Pat("hat", "..x...x...x...x.", 16, 0.06); break;
                case "debate":
                    s = new Song(132, 32); ch = "Dm Dm Bb Bb Gm Gm A A".Split(' ');
                    for (int b = 0; b < 8; b++) { int[] c = Song.Chord(ch[b], 2); int[] o = { 0, 0, 12, 0, 7, 0, 12, 7 }; for (int i = 0; i < 8; i++) s.Note("bajo2", c[0] + o[i], b * 4 + i * 0.5, 0.4, 0.4); s.Strum(ch[b], b * 4 + 1.5, 0.3, 0.14, false, 0.3); s.Strum(ch[b], b * 4 + 3, 0.3, 0.14, true, 0.3); }
                    s.Mel("pizz", 0, "D5:1 A4:.5 D5:.5 F5:1 E5:1 | D5:.5 C#5:.5 D5:1 A4:2 | D5:1 Bb4:.5 D5:.5 F5:1 G5:1 | F5:.5 E5:.5 D5:1 Bb4:2 | G5:1 D5:.5 G5:.5 Bb5:1 A5:1 | G5:.5 F5:.5 D5:1 G4:2 | A5:1 E5:.5 A5:.5 C#6:1 B5:1 | A5:.5 G5:.5 E5:1 C#5:2", 0.5, -0.2); s.Pat("hat", "x.x.x.x.x.x.x.x.", 8, 0.22); s.Pat("aro", "x.......x.......", 8, 0.3); s.Pat("bombo", "x.....x.x.......", 8, 0.5); break;
                case "baile":
                    s = new Song(120, 96); ch = "Am Am F G Am Am F E Am F C G Am F E E F G Am Am F G E E".Split(' ');
                    s.Mel("acor", 16, "A4:.5 C5:.5 E5:1 E5:.5 D5:.5 C5:1 | C5:.5 D5:.5 E5:1 A4:2 | F5:.5 E5:.5 C5:1 A4:.5 C5:.5 F5:1 | E5:.5 D5:.5 B4:1 E4:2 | A5:1 G5:.5 E5:.5 C5:1 E5:1 | F5:1 E5:.5 C5:.5 A4:2 | G5:1 E5:.5 C5:.5 G4:1 C5:1 | D5:1 B4:.5 D5:.5 G5:2 | A5:1 G5:.5 E5:.5 C5:1 E5:1 | F5:1 A5:.5 F5:.5 C5:2 | E5:.5 F5:.5 E5:.5 D5:.5 E5:1 G#4:1 | B4:1 E5:1 G#5:2 | A5:.5 A5:.5 F5:1 C5:.5 F5:.5 A5:1 | B5:.5 B5:.5 G5:1 D5:.5 G5:.5 B5:1 | C6:1 B5:.5 A5:.5 E5:1 A5:1 | C6:.5 B5:.5 A5:1 E5:2 | A5:.5 A5:.5 F5:1 C5:.5 F5:.5 A5:1 | B5:.5 B5:.5 G5:1 D5:.5 G5:.5 B5:1 | E5:.5 F5:.5 G#5:.5 B5:.5 D6:1 B5:1 | E6:1 B5:1 E5:2", 0.42);
                    for (int b = 0; b < 24; b++) { int[] c = Song.Chord(ch[b], 2); for (int i = 0; i < 8; i++) s.Note("bajo2", c[0] + (i % 2 == 1 ? 12 : 0), b * 4 + i * 0.5, 0.4, 0.36); foreach (double q in new[] { 0.5, 1.5, 2.5, 3.5 }) s.Strum(ch[b], b * 4 + q, 0.25, 0.13, q % 1 > 0, 0.3); }
                    s.Pat("bombo", "x...x...x...x...", 24, 0.6); s.Pat("palma", "....x.......x...", 24, 0.5); s.Pat("hat", "..x...x...x...x.", 24, 0.24); s.Pat("cast", "x..xx.x.x..xx.x.", 20, 0.16, 0.4, 4); break;
                case "canas":
                    s = new Song(114, 64); ch = "Am G F E Am G F E Dm G C F Dm E Am E".Split(' ');
                    for (int b = 0; b < 16; b++) { double[] q = { 0, 0.75, 1.5, 2, 2.75, 3.5 }; for (int i = 0; i < q.Length; i++) s.Strum(ch[b], b * 4 + q[i], 0.5, i % 3 == 0 ? 0.26 : 0.17, i % 2 == 1, 0.25); }
                    Bajo(s, ch, "bajo", 0.5, new[] { 0, 1.5, 2, 3.5 }, true); s.Pat("palma", "x..x..x.x..x..x.", 16, 0.34, -0.35); s.Pat("palma", "..x..x...xx..x..", 16, 0.2, 0.4); s.Pat("bombo", "x......x..x.....", 16, 0.4);
                    s.Mel("lead", 0, "-:4 | -:2 B4:.5 C5:.5 D5:1 | C5:1.5 A4:.5 F4:1 A4:1 | G#4:1 B4:1 E5:2 | -:4 | -:2 D5:.5 E5:.5 F5:1 | E5:.5 F5:.5 E5:.5 C5:.5 A4:2 | B4:.5 C5:.5 B4:.5 A4:.5 G#4:2 | F5:1.5 E5:.5 D5:1 A4:1 | G5:1.5 F5:.5 D5:1 B4:1 | E5:1.5 G5:.5 C6:2 | A5:1 G5:.5 F5:.5 C5:2 | D5:.5 E5:.5 F5:1 A5:1 F5:1 | E5:.5 F5:.5 E5:.5 D5:.5 B4:2 | C5:.5 B4:.5 A4:3 | -:4", 0.32); break;
                case "sigilo":
                    s = new Song(100, 32); s.Mel("pizz", 0, "A3:.5 -:.5 C4:.5 -:.5 E4:.5 D#4:.5 -:1 | A3:.5 -:.5 C4:.5 -:.5 D4:.5 C#4:.5 C4:.5 B3:.5 | A3:.5 -:.5 C4:.5 -:.5 E4:.5 F4:.5 -:1 | E4:.5 -:.5 D#4:.5 -:.5 E4:1 -:1 | D4:.5 -:.5 F4:.5 -:.5 A4:.5 G#4:.5 -:1 | A3:.5 -:.5 C4:.5 -:.5 E4:.5 D#4:.5 -:1 | F4:.5 E4:.5 D#4:.5 D4:.5 C4:.5 B3:.5 A#3:.5 A3:.5 | E3:.5 -:.5 G#3:.5 -:.5 B3:1 -:1", 0.75);
                    ch = "Am Am Am E Dm Am F E".Split(' '); Bajo(s, ch, "bajo", 0.42, new[] { 0, 2.0 }, false); s.Pat("aro", "....x.....x.x...", 8, 0.2, 0.4); s.Pat("hat", "x...x...x...x...", 8, 0.12, -0.4); s.Mel("camp", 0, "-:3 A5:.5 G#5:.5 | -:4 | -:3 C6:.5 B5:.5 | -:4 | -:3 F5:.5 E5:.5 | -:4 | -:4 | -:2 E6:2", 0.16, 0.3); break;
                case "combate":
                    s = new Song(150, 64); ch = "Em Em C D Em Em C B Am Am Em Em C D B B".Split(' ');
                    for (int b = 0; b < 16; b++) { int[] c = Song.Chord(ch[b], 2); for (int i = 0; i < 16; i++) if (i % 4 != 1) s.Note("bajo2", c[0] + (i % 8 == 6 ? 12 : i % 8 == 7 ? 10 : 0), b * 4 + i * 0.25, 0.22, 0.42); s.Strum(ch[b], b * 4, 0.8, 0.2, false, 0.35); s.Strum(ch[b], b * 4 + 1.5, 0.5, 0.18, true, 0.35); s.Strum(ch[b], b * 4 + 3, 0.6, 0.2, false, 0.35); }
                    s.Mel("lead", 0, "E5:.75 G5:.75 B5:.5 A5:.5 G5:.5 F#5:.5 G5:.5 | E5:1 B4:.5 D5:.5 E5:2 | C5:.75 E5:.75 G5:.5 F#5:.5 E5:.5 D5:.5 E5:.5 | F#5:1 D5:.5 E5:.5 F#5:2 | E5:.75 G5:.75 B5:.5 C6:.5 B5:.5 A5:.5 G5:.5 | B5:1 E5:.5 G5:.5 B5:2 | C6:.75 B5:.75 A5:.5 G5:.5 F#5:.5 E5:.5 G5:.5 | F#5:1 D#5:1 B4:2 | A5:.75 C6:.75 E6:.5 D6:.5 C6:.5 B5:.5 A5:.5 | C6:1 A5:.5 B5:.5 C6:2 | B5:.75 G5:.75 E5:.5 G5:.5 B5:.5 A5:.5 G5:.5 | E5:1 G5:1 B5:2 | C6:1 B5:.5 A5:.5 G5:1 E5:1 | D6:1 C6:.5 B5:.5 A5:1 F#5:1 | B5:.5 A5:.5 F#5:.5 D#5:.5 F#5:.5 A5:.5 B5:1 | D#6:2 B5:2", 0.4); s.Pat("bombo", "x...x...x..xx...", 16, 0.62); s.Pat("caja", "....x.......x..o", 16, 0.42); s.Pat("hat", "x.x.x.x.x.x.x.x.", 16, 0.2, 0.3); s.Drum("plato", 0, 0.3); s.Drum("plato", 32, 0.3); break;
                case "jefe":
                    s = new Song(132, 64); ch = "Dm Dm Bb Bb F F C C Dm Dm Bb Bb Gm Gm A A".Split(' ');
                    for (int b = 0; b < 16; b++) { foreach (int m in Song.Chord(ch[b], 3)) { s.Note("coro", m, b * 4, 3.9, 0.24, -0.3); s.Note("coro", m + 12, b * 4, 3.9, 0.17, 0.3); } int r = Song.Chord(ch[b], 2)[0]; for (int i = 0; i < 8; i++) s.Note("bajo2", r + (i == 7 ? 7 : 0), b * 4 + i * 0.5, 0.42, 0.46); }
                    s.Mel("metal", 0, "D4:3 F4:1 | A4:3 G4:1 | F4:3 D4:1 | Bb3:4 | A4:3 C5:1 | F5:3 E5:1 | E5:2 C5:1 G4:1 | C5:4 | D5:3 F5:1 | A5:3 G5:1 | F5:2 D5:2 | Bb4:4 | D5:2 G5:2 | Bb5:3 A5:1 | A5:4 | C#5:2 E5:2", 0.42);
                    s.Mel("cenc", 0, "D5:.5 D5:.25 F5:.75 D5:.5 A5:.5 G5:.5 F5:.5 D5:.5 | D5:.5 D5:.25 F5:.75 D5:.5 C5:.5 D5:1 -:.5 | Bb4:.5 Bb4:.25 D5:.75 Bb4:.5 F5:.5 D5:.5 C5:.5 Bb4:.5 | Bb4:.5 Bb4:.25 D5:.75 F5:.5 D5:1.5 -:.5 | F5:.5 F5:.25 A5:.75 F5:.5 C6:.5 A5:.5 G5:.5 F5:.5 | F5:.5 F5:.25 A5:.75 G5:.5 F5:1.5 -:.5 | E5:.5 E5:.25 G5:.75 E5:.5 C6:.5 G5:.5 E5:.5 C5:.5 | C5:.5 E5:.5 G5:.5 E5:.5 C5:1.5 -:.5", 0.22, 0.3);
                    s.Pat("taiko", "x...x.x.x...x.xx", 16, 0.75); s.Pat("caja", "....x.......x...", 8, 0.4, 0, 8); s.Pat("hat", "x.x.x.x.x.x.x.x.", 8, 0.18, 0.2, 8); for (int b = 0; b < 16; b += 4) s.Drum("plato", b * 4, 0.36); break;
                default:
                    s = new Song(72, 32); ch = "Cm Ab Fm G Cm Ab Fm G".Split(' ');
                    for (int b = 0; b < 8; b++) { int[] c = Song.Chord(ch[b], 3); for (int i = 0; i < 4; i++) s.Note("guit", c[i % 3] + (i == 3 ? 12 : 0), b * 4 + i, 1.2, 0.4, 0.2); s.Note("bajo", c[0] - 12, b * 4, 2, 0.4); foreach (int m in c) s.Note("pad", m + 12, b * 4, 3.8, 0.08); }
                    s.Mel("acor", 0, "G4:1.5 Ab4:.5 G4:1 Eb4:1 | C5:2 Bb4:.5 Ab4:.5 G4:1 | F4:1.5 G4:.5 Ab4:1 C5:1 | B4:2 G4:2 | Eb5:1.5 D5:.5 C5:1 G4:1 | Ab4:1.5 Bb4:.5 C5:2 | D5:1 C5:.5 Ab4:.5 F4:1 Ab4:1 | G4:3 -:1", 0.3); break;
            }
            s.Finish(); return s;
        }
    }

    public static class Audio
    {
        [StructLayout(LayoutKind.Sequential)]
        struct Fmt { public ushort tag, ch; public uint rate, avg; public ushort align, bits, cb; }
        [StructLayout(LayoutKind.Sequential)]
        struct Hdr { public IntPtr data; public uint len, rec; public IntPtr user; public uint flags, loops; public IntPtr next, res; }
        [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr h, uint dev, ref Fmt f, IntPtr cb, IntPtr inst, uint flags);
        [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr h, IntPtr hdr, int size);
        [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(IntPtr h, IntPtr hdr, int size);
        [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr h, IntPtr hdr, int size);
        [DllImport("winmm.dll")] static extern int waveOutReset(IntPtr h);
        [DllImport("winmm.dll")] static extern int waveOutClose(IntPtr h);
        class Voice { public float[] s; public double pos, rate; public float l, r; }
        const int FR = 1024, NB = 4;
        static readonly object lk = new object();
        static readonly List<Voice> voices = new List<Voice>();
        static Dictionary<string, float[]> fx = new Dictionary<string, float[]>();
        static readonly Dictionary<string, Song> songs = new Dictionary<string, Song>();
        static Song cur, old; static int curPos, oldPos; static float oldVol; static bool loop = true; static string want = "", playing = "";
        static float mv = 0.5f, sv = 0.6f, duck = 1; static volatile bool run; static readonly Stopwatch sw = Stopwatch.StartNew(); static double stampT; static long stampF; static bool device;
        public static bool HasDevice { get { return device; } } public static bool Corre { get { return run; } }
        public static string Playing { get { return playing; } }
        public static float Peak;
        public static void Start()
        {
            run = true;
            Thread t = new Thread(Load); t.IsBackground = true; t.Priority = ThreadPriority.BelowNormal; t.Start();
            Thread m = new Thread(Loop); m.IsBackground = true; m.Priority = ThreadPriority.AboveNormal; m.Start();
        }
        public static void Stop() { run = false; Thread.Sleep(60); }
        static void Load()
        {
            Dictionary<string, float[]> e = Synth.Effects(); lock (lk) fx = e;
            List<string> left = new List<string>(Musica.Todas);
            while (left.Count > 0 && run)
            {
                string w; lock (lk) w = want; string n = left.Contains(w) ? w : left[0]; left.Remove(n); Song s = Musica.Make(n);
                lock (lk) { songs[n] = s; if (want == n && playing != n) Begin(n); }
            }
            Song.ClearCache();
        }
        static void Begin(string n) { old = cur; oldPos = curPos; oldVol = cur == null ? 0 : 1; cur = songs[n]; curPos = 0; playing = n; stampF = 0; stampT = sw.Elapsed.TotalSeconds + 0.07; }
        public static void Music(string n, bool looped = true)
        {
            lock (lk) { loop = looped; if (n == want && playing == n && looped) return; want = n; if (n == "") { old = cur; oldPos = curPos; oldVol = 1; cur = null; playing = ""; } else if (songs.ContainsKey(n)) Begin(n); }
        }
        public static bool Ready(string n) { lock (lk) return songs.ContainsKey(n); }
        public static double MusicTime { get { lock (lk) return playing != want ? -1 : stampF / (double)Song.SR - (NB - 1) * FR / (double)Song.SR + (sw.Elapsed.TotalSeconds - stampT); } }
        public static void Play(string n, double vol = 1, double pitch = 1, double pan = 0)
        {
            lock (lk)
            {
                float[] s; if (!fx.TryGetValue(n, out s) || voices.Count > 28) return;
                Voice v = new Voice(); v.s = s; v.rate = pitch; v.l = (float)(vol * Math.Min(1, 1 - pan)); v.r = (float)(vol * Math.Min(1, 1 + pan)); voices.Add(v);
            }
        }
        public static void Apply() { mv = (float)(Ajustes.Music * Ajustes.Music * 0.6); sv = (float)(Ajustes.Sfx * Ajustes.Sfx * 0.9); }
        public static void Duck(bool on) { duck = on ? 0.35f : 1; }
        static float md = 1;
        static void Mix(short[] o)
        {
            lock (lk)
            {
                float[] l = new float[FR], r = new float[FR];
                if (cur != null)
                {
                    stampF = curPos; stampT = sw.Elapsed.TotalSeconds;
                    for (int i = 0; i < FR; i++) { md += (duck - md) * 0.0004f; if (curPos >= cur.Len) { if (!loop) { continue; } curPos = 0; } l[i] += cur.L[curPos] * mv * md; r[i] += cur.R[curPos] * mv * md; curPos++; }
                }
                if (old != null && oldVol > 0)
                {
                    for (int i = 0; i < FR && oldVol > 0; i++) { if (oldPos >= old.Len) oldPos = 0; l[i] += old.L[oldPos] * mv * oldVol; r[i] += old.R[oldPos] * mv * oldVol; oldPos++; oldVol -= 0.00004f; }
                    if (oldVol <= 0) old = null;
                }
                for (int k = voices.Count - 1; k >= 0; k--)
                {
                    Voice v = voices[k]; int i = 0;
                    for (; i < FR; i++) { int p = (int)v.pos; if (p + 1 >= v.s.Length) break; float f = (float)(v.pos - p), x = v.s[p] * (1 - f) + v.s[p + 1] * f; l[i] += x * v.l * sv; r[i] += x * v.r * sv; v.pos += v.rate; }
                    if (i < FR) voices.RemoveAt(k);
                }
                float pk = 0;
                for (int i = 0; i < FR; i++) { float a = Lim(l[i]), b = Lim(r[i]); pk = Math.Max(pk, Math.Abs(a)); o[i * 2] = (short)(a * 32000); o[i * 2 + 1] = (short)(b * 32000); }
                Peak = Math.Max(Peak * 0.98f, pk);
            }
        }
        static float Lim(float x) { return Math.Abs(x) < 0.8f ? x : Math.Sign(x) * (0.8f + 0.2f * (float)Math.Tanh((Math.Abs(x) - 0.8f) * 5)); }
        static void Loop()
        {
            short[] buf = new short[FR * 2]; int hs = Marshal.SizeOf(typeof(Hdr)); int fo = (int)Marshal.OffsetOf(typeof(Hdr), "flags");
            while (run)
            {
                IntPtr h; Fmt f = new Fmt(); f.tag = 1; f.ch = 2; f.rate = Song.SR; f.bits = 16; f.align = 4; f.avg = Song.SR * 4;
                using (AutoResetEvent ev = new AutoResetEvent(false))
                {
                    int rc = waveOutOpen(out h, 0xFFFFFFFF, ref f, ev.SafeWaitHandle.DangerousGetHandle(), IntPtr.Zero, 0x50000);
                    if (rc != 0)
                    {
                        device = false; double until = sw.Elapsed.TotalSeconds + 2, t = sw.Elapsed.TotalSeconds;
                        while (run && t < until) { Mix(buf); t += FR / (double)Song.SR; while (run && sw.Elapsed.TotalSeconds < t) Thread.Sleep(2); }
                        continue;
                    }
                    device = true; IntPtr[] hd = new IntPtr[NB], da = new IntPtr[NB]; bool ok = true;
                    for (int i = 0; i < NB; i++)
                    {
                        da[i] = Marshal.AllocHGlobal(FR * 4); hd[i] = Marshal.AllocHGlobal(hs); Hdr x = new Hdr(); x.data = da[i]; x.len = FR * 4; Marshal.StructureToPtr(x, hd[i], false); waveOutPrepareHeader(h, hd[i], hs);
                        Mix(buf); Marshal.Copy(buf, 0, da[i], buf.Length); ok &= waveOutWrite(h, hd[i], hs) == 0;
                    }
                    int n = 0; double last = sw.Elapsed.TotalSeconds;
                    while (run && ok)
                    {
                        if ((Marshal.ReadInt32(hd[n], fo) & 1) != 0) { Mix(buf); Marshal.Copy(buf, 0, da[n], buf.Length); ok = waveOutWrite(h, hd[n], hs) == 0; n = (n + 1) % NB; last = sw.Elapsed.TotalSeconds; }
                        else { ev.WaitOne(20); if (sw.Elapsed.TotalSeconds - last > 2) ok = false; }
                    }
                    waveOutReset(h); for (int i = 0; i < NB; i++) { waveOutUnprepareHeader(h, hd[i], hs); Marshal.FreeHGlobal(hd[i]); Marshal.FreeHGlobal(da[i]); }
                    waveOutClose(h); if (run) Thread.Sleep(300);
                }
            }
        }
    }
}
