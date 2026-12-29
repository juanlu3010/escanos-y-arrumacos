using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Input;
using System.Windows.Media;

namespace Arrumacos
{
    public class Paso { public char t; public string who, txt; public char ex = 'n'; public int n; }

    public static class Textos
    {
        public static readonly Dictionary<string, Dictionary<string, string>> Per = new Dictionary<string, Dictionary<string, string>>();
        public static readonly Dictionary<string, List<string>> Trama = new Dictionary<string, List<string>>();
        public static readonly Dictionary<string, List<string>> Par = new Dictionary<string, List<string>>();
        public static readonly List<string[]> Debate = new List<string[]>();
        public static readonly string[] Claves;
        static IEnumerable<string> Lines(string name)
        {
            Assembly a = Assembly.GetExecutingAssembly(); string r = a.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith(name)); if (r == null) yield break;
            using (StreamReader s = new StreamReader(a.GetManifestResourceStream(r), Encoding.UTF8)) { string l; while ((l = s.ReadLine()) != null) { l = l.Trim(); if (l.Length > 0) yield return l; } }
        }
        static Textos()
        {
            List<string> k = new List<string>(); for (int c = 0; c < 6; c++) foreach (string s in new[] { "a", "m", "d", "t", "p", "yd", "yt", "yp" }) k.Add(s + c);
            k.AddRange(new[] { "a6", "jefe", "ayuda", "win1", "win2", "lose1", "lose2", "fr", "fa", "fc", "yfr", "yfa", "yfc" }); Claves = k.ToArray();
            string sec = "";
            foreach (string l in Lines("trama.txt"))
            {
                if (l.StartsWith("# ")) { sec = l.Substring(2).Trim(); Trama[sec] = new List<string>(); continue; }
                if (sec == "debate") Debate.Add(l.Split('|').Select(x => x.Trim()).ToArray()); else Trama[sec].Add(l);
            }
            foreach (string f in new[] { "elenco1.txt", "elenco2.txt", "elenco3.txt" }) foreach (string l in Lines(f))
                {
                    if (l.StartsWith("# ")) { sec = l.Substring(2).Trim(); Per[sec] = new Dictionary<string, string>(); continue; }
                    int i = l.IndexOf('='); if (i > 0) Per[sec][l.Substring(0, i).Trim()] = l.Substring(i + 1).Trim();
                }
            foreach (string l in Lines("parejas.txt")) { if (l.StartsWith("# ")) { sec = l.Substring(2).Trim(); Par[sec] = new List<string>(); continue; } Par[sec].Add(l); }
        }
        public static bool Tiene(string id) { return Per.ContainsKey(id); }
        public static string De(string id, string clave) { Dictionary<string, string> d; string s; return Per.TryGetValue(id, out d) && d.TryGetValue(clave, out s) ? s : null; }
        // {X} nombre del oyente, {o|a} género del oyente
        public static string Voz(string s, Personaje oyente) { return s == null ? "" : Regex.Replace(s.Replace("{X}", oyente.corto), @"\{([^|{}]*)\|([^|{}]*)\}", m => m.Groups[oyente.ella ? 2 : 1].Value); }
        public static string Narra(string s, Partida p) { return E(s.Replace("{yo}", p.Yo.corto).Replace("{tu}", p.Tu.corto)); }
        // «y» pasa a «e» ante nombres que empiezan por i
        public static string E(string s) { return Regex.Replace(s, @"\by (?=I[a-záéíóú])", "e "); }
        public static List<string> Pareja(string a, string b) { List<string> l; if (Par.TryGetValue(a + "+" + b, out l) || Par.TryGetValue(b + "+" + a, out l)) return l; return new List<string>(); }
        public static void Parte(string s, out char ex, out string txt) { ex = 'n'; txt = s.Trim(); if (txt.Length > 3 && txt[0] == '[' && txt[2] == ']') { ex = txt[1]; txt = txt.Substring(3).Trim(); } }
    }

    public static class Guion
    {
        public static readonly int[] Caps =
#if BASE
            { 0, 1, 5 };
#else
            { 0, 1, 2, 3, 4, 5, 6 };
#endif
        public static readonly string[] Tipos = { "d", "t", "p" }; public static readonly string[] TipoNombre = { "Descaro", "Ternura", "Pulla" };
        public static int Siguiente(int cap) { int i = Array.IndexOf(Caps, cap); return i >= 0 && i + 1 < Caps.Length ? Caps[i + 1] : -1; }
        static void Say(List<Paso> o, Personaje who, Personaje to, string s) { if (s == null) s = "[n] ..."; foreach (string part in s.Split(new[] { "||" }, StringSplitOptions.None)) { Paso q = new Paso(); q.t = 'P'; q.who = who.id; Textos.Parte(Textos.Voz(part, to), out q.ex, out q.txt); o.Add(q); } }
        static void Cmd(List<Paso> o, char t, string txt, int n = 0) { Paso q = new Paso(); q.t = t; q.txt = txt; q.n = n; o.Add(q); }
        public static int Valor(Partida p, int cap, int tipo) { string m = Textos.De(p.tu, "m" + cap) ?? "D-P"; string k = "DTP"; return k[tipo] == m[0] ? 1 : k[tipo] == m[2] ? -1 : 0; }
        static int Hash(Partida p, int salt) { int h = 17 + salt * 31; foreach (char c in p.yo + p.tu) h = (h * 33 + c) & 0xffffff; return h; }
        public static string Opcion(Partida p, int cap, int tipo) { char e; string t; Textos.Parte(Textos.Voz(Textos.De(p.yo, "y" + Tipos[tipo] + cap), p.Tu), out e, out t); return t; }
        // El guion de un capítulo depende solo de la pareja y de lo ya decidido: así se puede guardar y recuperar en cualquier línea.
        public static List<Paso> Capitulo(Partida p) { return Lineas(p, p.cap <= 6 && p.final < 0 ? "cap" + p.cap : "fin" + p.final); }
        public static List<Paso> Lineas(Partida p, string sec)
        {
            List<Paso> o = new List<Paso>(); int c = p.cap; Personaje yo = p.Yo, tu = p.Tu;
            foreach (string l in Textos.Trama[sec])
            {
                if (l[0] != '@') { char k = l[0]; Cmd(o, k, Textos.Narra(l.Substring(2).Trim(), p)); continue; }
                string[] a = l.Split(new[] { ' ' }, 2); string arg = a.Length > 1 ? a[1] : "";
                switch (a[0])
                {
                    case "@fondo": Cmd(o, 'F', arg); break;
                    case "@musica": Cmd(o, 'S', arg); break;
                    case "@sonido": Cmd(o, 'X', arg); break;
                    case "@carta": Cmd(o, 'K', arg); break;
                    case "@colau": Cmd(o, 'B', "", 1); break;
                    case "@quitacolau": Cmd(o, 'B', "", 0); break;
                    case "@fin": Cmd(o, 'Z', "", int.Parse(arg)); break;
                    case "@cameo":
                        {
                            string pre = c + "." + arg + " ="; List<string> cand = Textos.Trama["cameos"].Where(x => x.StartsWith(pre)).Select(x => x.Substring(pre.Length).Trim()).Where(x => !x.StartsWith(p.yo + ":") && !x.StartsWith(p.tu + ":")).ToList();
                            if (cand.Count > 0) { string s = cand[Hash(p, c * 7 + int.Parse(arg)) % cand.Count]; int i = s.IndexOf(':'); Paso q = new Paso(); q.t = 'P'; q.who = s.Substring(0, i); Textos.Parte(s.Substring(i + 1), out q.ex, out q.txt); o.Add(q); } break;
                        }
                    case "@par": foreach (string s in Textos.Pareja(p.yo, p.tu).Where(x => x.StartsWith(arg + " "))) { int i = s.IndexOf(':'); string id = s.Substring(2, i - 2).Trim(); Say(o, Elenco.Get(id), id == p.yo ? tu : yo, s.Substring(i + 1)); } break;
                    case "@tu": Say(o, tu, yo, Textos.De(p.tu, arg)); break;
                    case "@yo": Say(o, yo, tu, Textos.De(p.yo, arg)); break;
                    case "@abre": Say(o, tu, yo, Textos.De(p.tu, "a" + c)); break;
                    case "@elige":
                        if (p.elec[c] < 0) { Cmd(o, 'E', ""); return o; }
                        Cmd(o, 'O', ""); { string s = Textos.De(p.yo, "y" + Tipos[p.elec[c]] + c); Say(o, yo, tu, "[" + "csn"[p.elec[c]] + "] " + s); }
                        Say(o, tu, yo, Textos.De(p.tu, Tipos[p.elec[c]] + c)); break;
                    case "@mini": if (p.mini[c] < 0) { Cmd(o, 'G', ""); return o; } Cmd(o, 'O', ""); break;
                    case "@resultado": Say(o, tu, yo, Textos.De(p.tu, (p.mini[c] == 1 ? "win" : "lose") + (1 + c % 2))); break;
                    case "@resultado6": if (p.mini[6] == 1) Cmd(o, 'C', "Has ganado. Me alegro por ti. De verdad. Estoy muy en paz."); else { Cmd(o, 'C', "Has perdido con dignidad. Eso también es fuerza."); Cmd(o, 'C', "Además, me habéis caído bien. Os abro."); } break;
                }
            }
            return o;
        }
        public static Mini Minijuego(Partida p)
        {
            switch (p.cap)
            {
                case 1: return new Debate(p);
#if !BASE
                case 2: return new Baile(p);
                case 3: return new Canas(p);
                case 4: return new Sigilo(p);
                case 6: return new Combate(p, true);
#endif
                default: return new Combate(p, false);
            }
        }
    }

    // ---------------------------------------------------------------- Novela visual
    public class Novela : Scene
    {
        public readonly Partida p; List<Paso> pasos; string fondo = "apagon"; string cameo; char exY = 'n', exT = 'n', exC = 'n'; bool colau, vistoY, vistoT; double inY, inT, inC, cardT, chars, T, blink = 2, shakeT, avisoT; int aviso; string quien = ""; FormattedText ft; string ftKey = ""; bool skip; double skipT; double pop; int finVisto = -1; double finT;
        static readonly char[] Exs = { 'n', 's', 'c', 't', 'e' }; int warm;
        public static Func<Partida, int> BotElige = delegate(Partida q) { int best = 0; for (int i = 0; i < 3; i++) if (Guion.Valor(q, q.cap, i) > Guion.Valor(q, q.cap, best)) best = i; return best; };
        public Novela(Partida p) { this.p = p; }
        public override bool CanPause { get { return true; } }
        public Paso Actual { get { return p.paso < pasos.Count ? pasos[p.paso] : null; } }
        public override void Enter()
        {
            pasos = Guion.Capitulo(p); if (p.paso >= pasos.Count) p.paso = Math.Max(0, pasos.Count - 1); string mus = "comedia";
            for (int i = 0; i < p.paso; i++) { Paso q = pasos[i]; if (q.t == 'S') mus = q.txt; else Visual(q); if (q.t == 'P') Habla(q, true); }
            Audio.Music(mus); Entra();
        }
        void Visual(Paso q) { if (q.t == 'F') fondo = q.txt; else if (q.t == 'B') colau = q.n == 1; }
        void Habla(Paso q, bool instant)
        {
            if (q.who == p.yo) { exY = q.ex; if (!vistoY) { vistoY = true; inY = instant ? 1 : 0; } } else if (q.who == p.tu) { exT = q.ex; if (!vistoT) { vistoT = true; inT = instant ? 1 : 0; } } else if (!instant) { if (cameo != q.who) inC = 0; cameo = q.who; exC = q.ex; }
        }
        // Avanza hasta la siguiente línea que necesita al jugador
        void Entra()
        {
            while (true)
            {
                Paso q = Actual; if (q == null) { SigCapitulo(); return; }
                if (q.t == 'F' || q.t == 'B') { Visual(q); p.paso++; continue; } if (q.t == 'S') { Audio.Music(q.txt); p.paso++; continue; } if (q.t == 'X') { Audio.Play(q.txt); shakeT = 0.6; p.paso++; continue; } if (q.t == 'O') { p.paso++; continue; }
                break;
            }
            Paso a = Actual; chars = 0; cardT = 0; quien = a.t == 'P' ? a.who : a.t.ToString(); if (a.t == 'P') { Habla(a, false); if (a.who == p.yo || a.who == p.tu) cameo = null; } else if (a.t != 'E') cameo = null;
            if (a.t == 'E' || a.t == 'G' || a.t == 'K' || a.t == 'Z') { if (a.t != 'K') skip = false; }
            if (a.t == 'G') { Mini m = Guion.Minijuego(p); int cap = p.cap; m.Done = delegate(bool w) { p.mini[cap] = w ? 1 : 0; if (w) p.Suma(1); p.Guardar(); Novela n = new Novela(p); n.aviso = w ? 1 : 0; n.avisoT = w ? 2.2 : 0; Game.Go(n); }; p.Guardar(); Game.Go(m); return; }
            if (a.t == 'Z') { finVisto = a.n; finT = 0; if (!p.replay) Ajustes.Unlock(p.yo, p.tu, a.n); }
            p.Guardar();
        }
        void SigCapitulo()
        {
            if (p.final >= 0) { Game.Go(new Titulo()); p.paso = Math.Max(0, pasos.Count - 1); return; }
            int s = Guion.Siguiente(p.cap); p.paso = 0; if (s < 0) p.final = p.CalculaFinal(); else p.cap = s; p.Guardar(); Novela n = new Novela(p); n.skip = false; Game.Go(n); quien = "-"; pasos = new List<Paso> { new Paso { t = 'W', txt = "" } };
        }
        void Avanza() { Paso a = Actual; if (a == null || a.t == 'W' || a.t == 'E' || a.t == 'G' || a.t == 'Z' || Game.Busy) return; p.paso++; Entra(); }
        void Elige(int i)
        {
            int v = Guion.Valor(p, p.cap, i); p.elec[p.cap] = i; p.Suma(v); aviso = v; avisoT = v != 0 ? 2.2 : 0; Audio.Play(v > 0 ? "corazon" : v < 0 ? "pierdecor" : "acierto"); if (v > 0) pop = 1; pasos = Guion.Capitulo(p); Entra();
        }
        int Largo { get { Paso a = Actual; return a == null || a.txt == null ? 0 : a.txt.Length; } }
        bool Texto(Paso a) { return a != null && (a.t == 'P' || a.t == 'N' || a.t == 'M' || a.t == 'C'); }
        public override void Update(double dt)
        {
            T += dt; inY = Math.Min(1, inY + dt * 3.5); inT = Math.Min(1, inT + dt * 3.5); inC = Math.Min(1, inC + dt * 4); cardT += dt; if (avisoT > 0) avisoT -= dt; if (shakeT > 0) shakeT -= dt; if (pop > 0) pop -= dt; blink -= dt; if (blink < -0.13) blink = 1.6 + Game.R.NextDouble() * 3; if (finVisto >= 0) finT += dt;
            Paso a = Actual; if (a == null) return;
            if (Texto(a) && chars < Largo) { double old = chars; chars += dt * 58; if ((int)(old / 3) != (int)(chars / 3) && !skip) { Personaje w = a.t == 'P' ? Elenco.Get(a.who) : null; Audio.Play("blip", 0.22, w == null ? (a.t == 'C' ? 0.45 : 1.5) : (w.ella ? 1.15 : 1.0) + (w.id.Length * 7 % 5) * 0.09 + Game.R.NextDouble() * 0.08); } }
            if (a.t == 'K' && cardT > 2.4) Avanza();
            if (skip || In.Down(Key.LeftCtrl, Key.RightCtrl)) { skipT -= dt; if (skipT <= 0 && (Texto(a) || a.t == 'K')) { skipT = 0.045; chars = Largo; Avanza(); } }
            if (warm < 30) { int ex = warm / 6, k = warm % 6; warm++; if (T > 0.3) Cachea(k < 3 ? p.Yo : p.Tu, Exs[ex], k % 3); else warm--; }
        }
        static void Cachea(Personaje q, char ex, int fr) { DrawingContext o = D.dc; DrawingVisual v = new DrawingVisual(); using (DrawingContext c = v.RenderOpen()) { D.dc = c; Art.DrawFigure(q, ex, fr, 0, 0, 1); } D.dc = o; }
        int Fr(string id) { Paso a = Actual; if (a != null && a.t == 'P' && a.who == id && chars < Largo && (int)(T * 9) % 2 == 0) return 2; return blink < 0 ? 1 : 0; }
        static double Ease(double t) { t = Math.Max(0, Math.Min(1, t)); return 1 - Math.Pow(1 - t, 3); }
        public override void Draw()
        {
            Paso a = Actual; double sh = shakeT > 0 ? Math.Sin(T * 80) * shakeT * 12 : 0; D.Push(sh, 0); Fondos.Draw(fondo); D.Pop();
            if (finVisto >= 0) { DrawFin(); return; }
            double br = Math.Sin(T * 2) * 0.004; bool hY = quien == p.yo, hT = quien == p.tu, otro = !hY && !hT; double sc = 1.03;
            if (colau) { D.Push(640, 800, 1, 1 + br); Art.DrawColau(quien == "C" ? 'c' : 'n', a != null && a.t == 'C' && chars < Largo && (int)(T * 9) % 2 == 0 ? 2 : blink < 0 ? 1 : 0, 0, -760, 0.86); D.Pop(); }
            if (vistoY) { D.Push(236 - (1 - Ease(inY)) * 460, 800, 1, 1 + br); Art.DrawFigure(p.Yo, exY, Fr(p.yo), 0, -790, sc * (hY ? 1.02 : 1), !hY && (hT || cameo != null)); D.Pop(); }
            if (vistoT) { D.Push(1044 + (1 - Ease(inT)) * 460, 800, 1, 1 + br); Art.DrawFigure(p.Tu, exT, Fr(p.tu), 0, -790, sc * (hT ? 1.02 : 1), !hT && (hY || cameo != null)); D.Pop(); }
            if (cameo != null) { D.Push(640, 800 + (1 - Ease(inC)) * 300, 1, 1 + br); Art.DrawFigure(Elenco.Get(cameo), exC, Fr(cameo), 0, -790, sc); D.Pop(); }
            if (a == null) return;
            if (a.t == 'K') { DrawCarta(a); if (In.MHit || In.Hit(Key.Space, Key.Enter)) { In.Eat(); Avanza(); } return; }
            Barra(); bool libre = true;
            if (a.t == 'E') { DrawOpciones(); libre = false; } else if (Texto(a)) Caja(a);
            if (avisoT > 0 && aviso != 0) { double y = 96 - (2.2 - avisoT) * 14, al = Math.Min(1, avisoT); D.Out(aviso > 0 ? "+1 corazón" : "-1 corazón", 640, y, 34, aviso > 0 ? "#ff8fb4" : "#9fb4d8", D.Ink, 5, 1, null, al); }
            if (libre && (In.MHit || In.Hit(Key.Space, Key.Enter))) { In.Eat(); if (skip) skip = false; else if (Texto(a) && chars < Largo) chars = Largo; else { Audio.Play("mueve", 0.6); Avanza(); } }
        }
        public static void Corazones(double x, double y, int n, double s, double pop = 0) { for (int i = 0; i < 10; i++) { double k = i == n - 1 && pop > 0 ? 1 + Math.Sin(pop * 3.14) * 0.7 : 1; D.Heart(x + i * s * 21, y, s * k, i < n ? (i >= 6 ? "#ff3f7f" : "#ff7fa6") : "#4a3a5c", D.Ink, 2.6); } }
        void Barra()
        {
            D.Rect(452, 12, 376, 58, 20, "#d82b1c3d", D.Ink, 3); D.Text("Afinidad con " + p.Tu.corto, 640, 17, 16, "#ffe9b8", 1, D.Body, true); Corazones(480, 53, p.cor, 1.7, pop); Paso a = Actual;
            if (a.t != 'E') { if (UI.Button(skip ? "Parar" : "Saltar »", 1010, 14, 118, 42, "#5a6fd6", 18)) { skip = !skip; } }
            if (UI.Button("Menú", 1140, 14, 118, 42, "#7a4a8c", 18)) { skip = false; Game.Paused = true; UI.Reset(); Audio.Duck(true); }
        }
        void Caja(Paso a)
        {
            bool per = a.t == 'P'; Personaje w = per ? Elenco.Get(a.who) : null; string c = per ? w.color : a.t == 'M' ? "#58b8a8" : a.t == 'C' ? "#4fae54" : "#8a7a9c"; D.Rect(92, 545, 1096, 166, 24, "#66000000"); D.Rect(92, 538, 1096, 166, 24, a.t == 'N' ? "#f0241a34" : "#f7fffaf0", D.Ink, 5); D.Rect(100, 546, 1080, 150, 18, null, c, 4);
            if (a.t != 'N') { string nm = per ? w.nombre : a.t == 'M' ? "Megafonía" : "Ada Colau"; double nw = D.Make(nm, 23, "#ffffff", D.Body, true).Width + 44, nx = per && a.who == p.tu ? 1160 - nw : a.t == 'C' || (per && a.who == cameo) ? 640 - nw / 2 : 120; D.Rect(nx, 516, nw, 42, 15, c, D.Ink, 4); D.Text(nm, nx + nw / 2, 522, 23, "#ffffff", 1, D.Body, true); }
            string col = a.t == 'N' ? "#f6eefc" : "#2a1b33", key = a.txt + a.t; if (ftKey != key) { ftKey = key; ft = D.Make(a.txt, 25, col, D.Body, a.t == 'C', 1020, 0, a.t == 'N' || a.t == 'M'); }
            ft.SetForegroundBrush(D.B(col)); int n = Math.Min(Largo, (int)chars); if (n < Largo) ft.SetForegroundBrush(Brushes.Transparent, n, Largo - n); D.dc.DrawText(ft, new System.Windows.Point(130, 566));
            if (n >= Largo) { double y = 676 + Math.Sin(T * 6) * 3; D.Heart(1156, y, 1.2, c, D.Ink, 2.5); }
        }
        void DrawOpciones()
        {
            D.Dim(0.25); string[] col = { "#e8457a", "#4a9fd0", "#e08a2a" }; D.Out("¿Qué le dices a " + p.Tu.corto + "?", 640, 330, 32, "#ffffff", D.Ink, 5);
            for (int i = 0; i < 3; i++)
            {
                double y = 392 + i * 104; bool hot; bool go = UI.Zone(190, y, 900, 92, out hot) || In.Hit((Key)((int)Key.D1 + i), (Key)((int)Key.NumPad1 + i)); D.Rect(190, y + 6, 900, 92, 20, "#66000000"); D.Rect(190, y - (hot ? 3 : 0), 900, 92, 20, hot ? "#ffffff" : "#f7fffaf0", D.Ink, 5); D.Rect(190, y - (hot ? 3 : 0), 150, 92, 20, col[i], D.Ink, 5);
                D.Text(Guion.TipoNombre[i], 265, y + 22 - (hot ? 3 : 0), 22, "#ffffff", 1, D.Body, true); D.Text((i + 1).ToString(), 265, y + 50, 17, "#ccffffff", 1, D.Body, true); FormattedText f = D.Make(Guion.Opcion(p, p.cap, i), 22, "#2a1b33", D.Body, false, 710); D.dc.DrawText(f, new System.Windows.Point(360, y + 46 - f.Height / 2 - (hot ? 3 : 0)));
                if (go) { In.Eat(); Elige(i); return; }
            }
        }
        void DrawCarta(Paso a)
        {
            string[] s = a.txt.Split('|'); double k = Ease(cardT * 2.2), o = cardT > 2 ? Math.Max(0, 1 - (cardT - 2) * 2.5) : 1; D.Alpha(o); D.Dim(0.62); D.Rect(0, 270, 1280 * k, 180, 0, "#e82b1c3d"); D.Rect(0, 270, 1280 * k, 6, 0, "#ff6f9c"); D.Rect(1280 * (1 - k), 444, 1280 * k, 6, 0, "#ffd36b"); D.Out(s[0].ToUpper(), 640 - (1 - k) * 300, 286, 30, "#ffd36b", D.Ink, 4); D.Out(s[1], 640 + (1 - k) * 300, 330, 60, "#ffffff", D.Ink, 7); D.Pop();
        }
        // ------------------------------------------------------------ Finales
        public static readonly string[] FinNombre = { "Final romántico", "Final de amistad", "Final de calabazas" };
        void DrawFin()
        {
            int f = finVisto; double k = Ease(finT * 1.2);
            if (f == 0)
            {
                double g = Ease((finT - 0.5) * 1.1), lean = g * 4.5; for (int i = 0; i < 26; i++) { double t = (finT * 0.25 + i * 0.137) % 1; D.Heart((i * 173) % 1280, 740 - t * 800, 1.4 + i % 4 * 0.7, D.A(i % 2 == 0 ? "#ff5f8f" : "#ffb0c8", Math.Sin(t * 3.14)), null, 0, Math.Sin(finT * 2 + i) * 18); }
                bool kiss = finT > 1.7; D.Push(640 - 260 + g * 116, 830, 1, 1, lean); Art.DrawFigure(p.Yo, 's', kiss ? 1 : 0, 0, -790, 1.05); D.Pop(); D.Push(640 + 260 - g * 116, 830, 1, 1, -lean); Art.DrawFigure(p.Tu, 's', kiss ? 1 : 0, 0, -790, 1.05); D.Pop();
                if (kiss) { double z = Ease((finT - 1.7) * 3); if (finT - 1.7 < 0.05) Audio.Play("beso"); D.Heart(640, 236, 9 * z + Math.Sin(finT * 5) * 0.5, "#ff5f8f", D.Ink, 6); D.Heart(618, 212, 2.2 * z, "#ffc4d6"); D.Out("¡MUAC!", 640, 200, 46 , "#ffffff", D.Ink, 6, 1, null, z); }
            }
            else if (f == 1)
            {
                D.Push(420, 800, 1, 1 + Math.Sin(finT * 2) * 0.004); Art.DrawFigure(p.Yo, 'n', blink < 0 ? 1 : 0, 0, -790, 1.05); D.Pop(); D.Push(860, 800, 1, 1 + Math.Cos(finT * 2) * 0.004); Art.DrawFigure(p.Tu, 'n', blink < 0 ? 1 : 0, 0, -790, 1.05); D.Pop();
                for (int s = -1; s <= 1; s += 2) { double j = Math.Max(0, Math.Sin(finT * 3)) * 16; D.Push(640 + s * (44 - j), 370, s, 1, 8); D.Path("M-34,-40 L26,-40 L20,46 L-26,46 Z", "#ffffff", D.Ink, 5); D.Path("M-36,-18 C-62,-18 -58,26 -30,24", null, D.Ink, 6); D.Rect(-28, -34, 50, 14, 4, "#8a5a3a"); D.Heart(-3, 8, 1.6, "#ff6f9c"); D.Pop(); }
            }
            else
            {
                D.Push(360, 800); Art.DrawFigure(p.Yo, 't', blink < 0 ? 1 : 0, 0, -790, 1.05); D.Pop(); double x = 900 + Ease(finT * 0.3) * 160; D.Push(x, 800 + Math.Abs(Math.Sin(finT * 5)) * -6 * (finT < 3 ? 1 : 0)); Art.DrawFigure(p.Tu, 'n', blink < 0 ? 1 : 0, 0, -790, 0.98); D.Pop();
                D.Push(640, 500, 1.5, 1.5, Math.Sin(finT * 2) * 4); D.Oval(0, 0, 84, 60, "#ee8a2e", D.Ink, 4); D.Oval(-30, 0, 38, 58, "#f59a42", D.Ink, 3); D.Oval(30, 0, 38, 58, "#e07c24", D.Ink, 3); D.Oval(0, 0, 32, 60, "#fbab58", D.Ink, 3); D.Path("M-8,-56 C-10,-76 4,-90 16,-90 L20,-80 C10,-76 8,-66 8,-56 Z", "#4f8a3f", D.Ink, 3.5); D.Path("M-20,-8 q6,8 12,0 M8,-8 q6,8 12,0 M-10,20 Q0,10 10,20", null, D.Ink, 4); D.Pop();
            }
            if (finT > (f == 0 ? 2.6 : 1.4))
            {
                double q = Ease((finT - (f == 0 ? 2.6 : 1.4)) * 2); D.Alpha(q); D.Rect(0, 548, 1280, 172, 0, "#e8241a34"); D.Rect(0, 548, 1280, 5, 0, f == 0 ? "#ff6f9c" : f == 1 ? "#6fe0a0" : "#ee8a2e"); D.Out(FinNombre[f].ToUpper(), 60, 562, 44, f == 0 ? "#ff9ab8" : f == 1 ? "#a8f0c0" : "#ffc07a", D.Ink, 5, 0); D.Text(Textos.E(p.Yo.nombre + " y " + p.Tu.nombre), 62, 622, 22, "#ffffff", 0, D.Body, true); if (!p.replay) Corazones(76, 676, p.cor, 1.7); D.Pop();
                if (UI.Button("Volver al título", 960, 578, 260, 52, "#e8457a", 21)) Game.Go(new Titulo()); if (UI.Button("Galería de finales", 960, 642, 260, 52, "#7a4a8c", 21)) Game.Go(new Galeria());
            }
        }
        double botT;
        public override void Bot(double dt)
        {
            botT += dt; Paso a = Actual; if (a == null || botT < 0.05) return; botT = 0; if (a.t == 'E') { Elige(BotElige(p)); return; } if (a.t == 'Z') return; chars = Largo; if (a.t != 'K' || cardT > 0.3) Avanza();
        }
        public double FinT { get { return finVisto >= 0 ? finT : -1; } }
    }
}
