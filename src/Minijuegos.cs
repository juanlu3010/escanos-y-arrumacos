using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;

namespace Arrumacos
{
    // ---------------------------------------------------------------- 2. Baile
    public class Baile : Mini
    {
        class Nota { public int l; public double t; public int st; public double fx; }
        const double Pulso = 0.5, Meta = 0.6, YM = 590, Vel = 340; List<Nota> ns; double t, paso, juicioT; int combo, maxCombo; double puntos; string juicio = ""; string jc = "#ffffff"; readonly double[] tecla = new double[4]; bool sonando; readonly HashSet<Nota> botHit = new HashSet<Nota>();
        static readonly string[] Col = { "#ff6f9c", "#4fb0e0", "#5fd08a", "#f0a040" }; static readonly double[] Rot = { -90, 180, 0, 90 };
        public Baile(Partida p) { this.p = p; }
        public override string Titulo { get { return "El baile de las dinamos"; } }
        public override string Musica { get { return "romance"; } }
        public override string[] Ayuda { get { return new[] { "Pulsa la flecha cuando llegue a la línea de abajo.", "Vale con las flechas del teclado o con WASD.", "Llena la batería hasta el " + (int)(Meta * 100) + "% antes de que acabe la canción." }; } }
        protected override string GanarTexto { get { return "Batería al " + (int)(puntos / ns.Count * 100) + "%. " + p.Tu.corto + " no te ha soltado la mano."; } }
        protected override string PerderTexto { get { return "Batería al " + (int)(puntos / ns.Count * 100) + "%. Hacía falta un " + (int)(Meta * 100) + "%. Nadie ha perdido un pie, eso sí."; } }
        protected override void Reset()
        {
            ns = new List<Nota>(); Random r = new Random(77 + intentos); int ant = -1;
            Action<double> add = delegate(double b) { int l; do l = r.Next(4); while (l == ant); ant = l; Nota n = new Nota(); n.l = l; n.t = b * Pulso; ns.Add(n); };
            for (int b = 8; b < 88; b++) { if (b < 16) { if (b % 2 == 0) add(b); } else if (b < 40) { if (b % 4 != 3) add(b); } else if (b < 64) { add(b); if (b % 8 == 2 || b % 8 == 5) add(b + 0.5); } else { add(b); if (b % 4 == 1 || b % 8 == 6) add(b + 0.5); } }
            ns = ns.OrderBy(n => n.t).ToList(); t = -1; puntos = 0; combo = maxCombo = 0; juicio = ""; sonando = false; botHit.Clear();
        }
        protected override void Tick(double dt)
        {
            for (int i = 0; i < 4; i++) tecla[i] = Math.Max(0, tecla[i] - dt * 6); if (juicioT > 0) juicioT -= dt; paso += dt; foreach (Nota n in ns) if (n.st > 0) n.fx += dt;
            if (Audio.Corre)
            {
                if (!sonando) { if (!Audio.Ready("baile")) return; Audio.Music("baile", false); sonando = true; t = -0.07; return; }
                double m = Audio.MusicTime; t += dt; double d = m - t; if (Math.Abs(d) > 0.09) t = m; else t += d * Math.Min(1, dt * 4);
            }
            else t += dt;
            Key[][] ks = { new[] { Key.Left, Key.A }, new[] { Key.Down, Key.S }, new[] { Key.Up, Key.W }, new[] { Key.Right, Key.D } };
            for (int l = 0; l < 4; l++) if (In.Hit(ks[l]))
                {
                    tecla[l] = 1; Nota n = ns.Where(q => q.l == l && q.st == 0 && Math.Abs(q.t - t) < 0.16).OrderBy(q => Math.Abs(q.t - t)).FirstOrDefault(); if (n == null) continue; double e = Math.Abs(n.t - t); n.st = 1; combo++; maxCombo = Math.Max(maxCombo, combo);
                    if (e < 0.06) { puntos += 1; Juicio("¡Olé!", "#ffd36b"); } else if (e < 0.11) { puntos += 0.8; Juicio("Bien", "#8ff0a8"); } else { puntos += 0.45; Juicio("Uy…", "#8fd8ff"); } Audio.Play("tic", 0.35, 0.8 + l * 0.12);
                }
            foreach (Nota n in ns) if (n.st == 0 && t - n.t > 0.16) { n.st = -1; combo = 0; Juicio("Pisotón", "#ff8fa3"); }
            if (t > 47.2) { Audio.Music("romance"); End(puntos / ns.Count >= Meta); }
        }
        void Juicio(string s, string c) { juicio = s; jc = c; juicioT = 0.5; }
        protected override void DrawGame()
        {
            Fondos.Draw("salon"); double bt = Math.Max(0, t) / Pulso, f = bt - Math.Floor(bt), sw = Math.Sin(bt * Math.PI) * (phase == 1 ? 1 : 0.3), hop = Math.Abs(Math.Sin(bt * Math.PI)) * 14; bool mal = juicio == "Pisotón" && juicioT > 0; char e = mal ? 't' : combo > 7 ? 'c' : 's';
            D.Push(220 + sw * 16, 760 - hop, 1, 1, sw * 5); Art.DrawFigure(p.Yo, mal ? 't' : combo > 7 ? 'c' : 'n', 0, 0, -740, 0.93); D.Pop(); D.Push(1060 - sw * 16, 760 - hop, 1, 1, -sw * 5); Art.DrawFigure(p.Tu, e, 0, 0, -740, 0.93); D.Pop();
            D.Rect(446, 70, 388, 640, 24, "#dd1f1432", D.Ink, 5); for (int l = 0; l < 4; l++) { double x = 506 + l * 89; D.Rect(x - 40, 80, 80, 620, 12, D.A(Col[l], 0.09 + tecla[l] * 0.28)); Flecha(x, YM, l, "#3a2a50", 1.02 + (f < 0.2 ? 0.06 : 0) + tecla[l] * 0.1, "#cfc0e0"); }
            D.ClipRect(446, 74, 388, 632); foreach (Nota n in ns) { double y = YM - (n.t - t) * Vel, x = 506 + n.l * 89; if (n.st == 1) { if (n.fx < 0.25) { D.Oval(x, YM, 40 + n.fx * 130, 40 + n.fx * 130, null, D.A(Col[n.l], 1 - n.fx * 4), 6); } continue; } if (y < 20 || y > 760) continue; if (n.st < 0) D.Alpha(0.35); Flecha(x, y, n.l, Col[n.l], 1, D.Ink); if (n.st < 0) D.Pop(); } D.Pop();
            double k = puntos / ns.Count; D.Rect(430, 14, 420, 40, 16, "#e82b1c3d", D.Ink, 4); D.Rect(440, 23, 400, 22, 8, "#4a3a5c"); D.Rect(440, 23, 400 * k, 22, 8, k >= Meta ? "#7cff8a" : "#ffd36b"); D.Line(440 + 400 * Meta, 18, 440 + 400 * Meta, 50, "#ffffff", 4); D.Out("Batería " + (int)(k * 100) + "%", 490, 23, 16, "#ffffff", D.Ink, 4);
            if (juicioT > 0) D.Out(juicio, 640, 470 - (0.5 - juicioT) * 40, 40, jc, D.Ink, 6, 1, null, Math.Min(1, juicioT * 4)); if (combo > 3) D.Out(combo + " seguidos", 640, 524, 24, "#ffffff", D.Ink, 4); if (phase == 1 && Audio.Corre && !sonando) D.Out("Afinando…", 640, 340, 40, "#ffffff", D.Ink, 5);
        }
        static void Flecha(double x, double y, int l, string c, double s, string st) { D.Push(x, y, s, s, Rot[l]); D.Path("M0,-34 L32,0 L14,0 L14,30 L-14,30 L-14,0 L-32,0 Z", c, st, 4.5); D.Path("M-20,-6 L0,-26", null, "#66ffffff", 5); D.Pop(); }
        protected override void Play(double dt) { Key[] ks = { Key.Left, Key.Down, Key.Up, Key.Right }; foreach (Key k in ks) In.KeyUp(k); foreach (Nota n in ns) if (n.st == 0 && t >= n.t - 0.01 && botHit.Add(n)) { if (n.t % 7 < 0.4) continue; In.KeyDown(ks[n.l]); } }
    }

    // ---------------------------------------------------------------- 3. Cañas
    public class Canas : Mini
    {
        static readonly string[] Bebida = { "Caña", "Clara", "Tinto de verano", "Vermut", "Mosto" }, Liq = { "#f3b63a", "#ffe27a", "#c8304a", "#7a3420", "#a8c850" }; const int Clientes = 8;
        List<Personaje> cola; int servidos, vidas, idx; List<int> pide = new List<int>(), puesto = new List<int>(); double ver, paciencia, maxP, entra, sale, enfado, botT; readonly double[] pulsa = new double[5];
        public Canas(Partida p) { this.p = p; }
        public override string Titulo { get { return "Que no se calienten"; } }
        public override string Musica { get { return "canas"; } }
        public override string[] Ayuda { get { return new[] { "Mira lo que pide cada cliente: el bocadillo se borra en unos segundos.", "Sirve esas bebidas, en cualquier orden, con clic o con las teclas 1 a 5.", "Atiende a " + Clientes + " clientes. Con 3 errores te quitan el delantal." }; } }
        protected override string GanarTexto { get { return "Ocho comandas y ni una caña caliente. " + p.Tu.corto + " te invita a la última."; } }
        protected override string PerderTexto { get { return "Has servido a " + servidos + " de " + Clientes + ". La barra ha pedido una comisión de investigación."; } }
        protected override void Reset() { cola = Elenco.Todos.Where(c => c.id != p.yo && c.id != p.tu).OrderBy(c => Game.R.Next()).ToList(); servidos = idx = 0; vidas = 3; Nuevo(); }
        void Nuevo() { pide.Clear(); puesto.Clear(); int n = servidos < 2 ? 2 : servidos < 5 ? 3 : 4; for (int i = 0; i < n; i++) pide.Add(Game.R.Next(5)); ver = 2.6 + n * 0.35 - servidos * 0.12; maxP = paciencia = 13 - servidos * 0.35; entra = 0; sale = 0; enfado = 0; botT = 0; idx++; }
        void Sirve(int i)
        {
            if (entra < 1 || sale > 0 || enfado > 0) return; pulsa[i] = 1; int quedan = pide.Count(x => x == i) - puesto.Count(x => x == i); if (quedan <= 0) { Falla(); return; }
            puesto.Add(i); Audio.Play("sirve", 0.7, 0.9 + i * 0.06); if (puesto.Count == pide.Count) { servidos++; sale = 0.01; Audio.Play("cristal"); Audio.Play("acierto"); }
        }
        void Falla() { vidas--; enfado = 1.1; Audio.Play("error"); }
        protected override void Tick(double dt)
        {
            for (int i = 0; i < 5; i++) pulsa[i] = Math.Max(0, pulsa[i] - dt * 5); if (enfado > 0) { enfado -= dt; if (enfado <= 0) { if (vidas <= 0) { End(false); return; } if (paciencia <= 0) { Nuevo(); return; } puesto.Clear(); ver = 1.7; paciencia = Math.Max(paciencia, 6.5); } return; }
            if (sale > 0) { sale += dt * 1.5; if (sale >= 1) { if (servidos >= Clientes) End(true); else Nuevo(); } return; } if (entra < 1) { entra = Math.Min(1, entra + dt * 2.6); return; }
            if (ver > 0) ver -= dt; paciencia -= dt; if (paciencia <= 0) { Falla(); return; } for (int i = 0; i < 5; i++) if (In.Hit((Key)((int)Key.D1 + i), (Key)((int)Key.NumPad1 + i))) { Sirve(i); return; }
        }
        static void Vaso(double x, double y, int t, double s)
        {
            D.Push(x, y, s, s); if (t == 3) { D.Path("M-17,-24 L17,-24 L13,24 L-13,24 Z", "#55ffffff", D.Ink, 4); D.Path("M-15,-10 L15,-10 L12,21 L-12,21 Z", Liq[3]); D.Oval(6, -14, 7, 7, "#6a9a3a", D.Ink, 2.5); D.Line(-8, -34, 8, -8, "#e8c878", 3); } else { D.Path("M-18,-32 L18,-32 L14,30 L-14,30 Z", "#55ffffff", D.Ink, 4); D.Path("M-16,-20 L16,-20 L12,27 L-12,27 Z", Liq[t]); if (t < 2) { D.Rect(-19, -38, 38, 18, 8, "#fffbe8", D.Ink, 3.5); D.Oval(-6, -36, 7, 6, "#fffbe8"); } if (t == 1) D.Oval(17, -30, 9, 9, "#ffe14a", D.Ink, 3); if (t == 2) { D.Rect(-9, -14, 11, 11, 2, "#99ffffff"); D.Rect(0, -2, 10, 10, 2, "#99ffffff"); D.Oval(16, -30, 8, 8, "#ff9a3a", D.Ink, 3); } if (t == 4) { D.Oval(-4, -10, 5, 5, "#6a8a2a"); D.Oval(5, -2, 5, 5, "#6a8a2a"); } } D.Line(-10, -14, -8, 16, "#88ffffff", 3.5); D.Pop();
        }
        protected override void DrawGame()
        {
            Fondos.Draw("cantina"); Personaje c = cola[(idx - 1 + cola.Count) % cola.Count]; double ox = (1 - entra) * -700 + (sale > 0.35 ? Math.Pow((sale - 0.35) / 0.65, 2) * 900 : 0), wob = entra < 1 || sale > 0.35 ? Math.Abs(Math.Sin(phT * 12)) * -10 : Math.Sin(phT * 2) * 2; char e = enfado > 0 ? 'e' : sale > 0 ? 'c' : paciencia < maxP * 0.3 ? 't' : 'n';
            Art.DrawFigure(p.Tu, sale > 0 ? 's' : enfado > 0 ? 't' : 'n', 0, 1130, 110, 0.86); Art.DrawFigure(c, e, 0, 560 + ox, 60 + wob, 0.95);
            D.Rect(-10, 500, 1300, 240, 0, "#8a5230", D.Ink, 5); D.Rect(-10, 480, 1300, 34, 6, "#d8984f", D.Ink, 5); D.Rect(-10, 486, 1300, 8, 0, "#f0bd7a");
            if (phase >= 1 && entra >= 1 && sale <= 0)
            {
                double w = 60 + pide.Count * 66; D.Rect(690, 92, w, 134, 24, "#fffaf0", D.Ink, 5); D.Path("M704,186 L660,214 L716,210 Z", "#fffaf0", D.Ink, 5); D.Rect(700, 176, 26, 38, 0, "#fffaf0"); bool vis = ver > 0 || enfado > 0; for (int i = 0; i < pide.Count; i++) if (vis) Vaso(690 + 62 + i * 66, 160, pide[i], 1); else D.Out("?", 690 + 62 + i * 66, 126, 50, "#c8b8d8", D.Ink, 4);
                double k = Math.Max(0, paciencia / maxP); D.Rect(690, 236, w, 16, 7, "#3b2a4a", D.Ink, 3); D.Rect(692, 238, (w - 4) * k, 12, 5, k < 0.3 ? "#ff5a5a" : "#8ff0a8");
            }
            if (enfado > 0) D.Out(paciencia <= 0 ? "¡Se ha hartado!" : "¡Eso no era!", 640, 292, 46, "#ff8fa3", D.Ink, 6); else if (sale > 0) D.Out("¡Marchando!", 640, 292, 46, "#8ff0a8", D.Ink, 6);
            D.Rect(430, 440, 260, 16, 7, "#b8bcc8", D.Ink, 4); for (int i = 0; i < puesto.Count; i++) Vaso(465 + i * 62 + (sale > 0.35 ? ox : 0), 408, puesto[i], 0.95);
            for (int i = 0; i < 5; i++)
            {
                double x = 80 + i * 226, y = 536 + pulsa[i] * 6; bool hot; bool go = UI.Zone(x, y, 212, 164, out hot, phase == 1); D.Rect(x, 544, 212, 164, 20, "#66000000"); D.Rect(x, y, 212, 164, 20, hot ? "#fff6e0" : "#f7e8cc", D.Ink, 5); D.Rect(x + 8, y + 8, 196, 14, 7, Liq[i]); Vaso(x + 106, y + 72, i, 1.1); D.Text(Bebida[i], x + 106, y + 114, 19, "#2a1b33", 1, D.Body, true); D.Oval(x + 28, y + 44, 16, 16, "#e8457a", D.Ink, 3.5); D.Text((i + 1).ToString(), x + 28, y + 32, 18, "#ffffff", 1, D.Body, true); if (go) Sirve(i);
            }
            D.Rect(20, 14, 330, 46, 18, "#e82b1c3d", D.Ink, 4); D.Text("Clientes " + servidos + "/" + Clientes, 40, 24, 20, "#ffe9b8", 0, D.Body, true); for (int i = 0; i < 3; i++) D.Heart(256 + i * 34, 38, 1.4, i < vidas ? "#ff5f8f" : "#4a3a5c", D.Ink, 3);
        }
        protected override void Play(double dt) { botT += dt; if (botT < 0.35 || entra < 1 || sale > 0 || enfado > 0) return; botT = 0; List<int> q = new List<int>(pide); foreach (int x in puesto) q.Remove(x); if (q.Count > 0) Sirve(q[0]); }
    }

    // ---------------------------------------------------------------- 4. Sigilo
    public class Sigilo : Mini
    {
        class Pe { public double x1, y1, x2, y2, v, x, y, a, giro, espera, amp, t; public bool ida, fijo; }
        const double Largo = 2700, Y0 = 138, Y1 = 648, Alc = 235, Ang = 0.47, VJ = 205; static readonly double[] Puntos = { 80, 960, 1700 };
        static readonly double[][] Cols = { new double[] { 330, 230 }, new double[] { 330, 540 }, new double[] { 640, 385 }, new double[] { 900, 215 }, new double[] { 900, 560 }, new double[] { 1180, 385 }, new double[] { 1450, 215 }, new double[] { 1450, 560 }, new double[] { 1700, 385 }, new double[] { 1960, 215 }, new double[] { 1960, 560 }, new double[] { 2220, 385 }, new double[] { 2460, 215 }, new double[] { 2460, 560 } };
        static readonly double[][] Plantas = { new double[] { 500, 605 }, new double[] { 770, 180 }, new double[] { 1050, 605 }, new double[] { 1310, 180 }, new double[] { 1580, 605 }, new double[] { 1840, 180 }, new double[] { 2090, 605 }, new double[] { 2340, 180 } }; const double RC = 36;
        List<Pe> pes; double px, py, alerta, foto, cam, step, T, face = 1; int vidas, punto; readonly List<double[]> rastro = new List<double[]>(); bool mueve; readonly Random R = new Random(5);
        public Sigilo(Partida p) { this.p = p; } public double X { get { return px; } }
        public override string Titulo { get { return "Exclusiva en el pasillo"; } }
        public override string Musica { get { return "sigilo"; } }
        public override string[] Ayuda { get { return new[] { "Cruza el pasillo hasta la puerta de los despachos. WASD o flechas.", "No pises la luz de los periodistas: las columnas la tapan.", "Dentro de una planta nadie te ve. Nadie mira nunca las plantas.", "Tienes 3 vidas y puntos de control por el camino." }; } }
        protected override string GanarTexto { get { return "Mañana la portada será una planta. " + p.Tu.corto + " todavía te agarra de la manga."; } }
        protected override string PerderTexto { get { return "Salís en la foto con los ojos cerrados. Los dos."; } }
        static Pe Ronda(double x1, double y1, double x2, double y2, double v) { Pe q = new Pe(); q.x1 = q.x = x1; q.y1 = q.y = y1; q.x2 = x2; q.y2 = y2; q.v = v; q.ida = true; q.a = q.giro = Math.Atan2(y2 - y1, x2 - x1); return q; }
        static Pe Fijo(double x, double y, double a, double amp) { Pe q = new Pe(); q.x = x; q.y = y; q.fijo = true; q.giro = a; q.a = a; q.amp = amp; return q; }
        protected override void Reset()
        {
            pes = new List<Pe> { Ronda(490, 180, 490, 560, 95), Ronda(775, 600, 775, 250, 95), Fijo(1060, 385, Math.PI, 1.3), Ronda(1320, 600, 1320, 250, 110), Ronda(1560, 190, 1850, 190, 85), Fijo(1840, 480, Math.PI, 1.2), Ronda(2090, 170, 2090, 540, 115), Ronda(2340, 600, 2340, 250, 120) };
            vidas = 3; punto = 0; T = 0; foto = 0; Coloca();
        }
        void Coloca() { px = Puntos[punto]; py = punto == 0 ? 385 : 385; alerta = 0; rastro.Clear(); for (int i = 0; i < 26; i++) rastro.Add(new[] { px - i * 2.0, py }); cam = Math.Max(0, Math.Min(Largo - 1280, px - 400)); }
        static double Rayo(double x, double y, double a, double max)
        {
            double dx = Math.Cos(a), dy = Math.Sin(a), best = max; foreach (double[] c in Cols) { double t0 = 0, t1 = best; if (!Corte(x, dx, c[0] - RC, c[0] + RC, ref t0, ref t1) || !Corte(y, dy, c[1] - RC, c[1] + RC, ref t0, ref t1)) continue; if (t0 > 0.01 && t0 < best) best = t0; } if (dy < 0) best = Math.Min(best, (Y0 - 20 - y) / dy); if (dy > 0) best = Math.Min(best, (Y1 + 20 - y) / dy); return Math.Max(0, best);
        }
        static bool Corte(double o, double d, double lo, double hi, ref double t0, ref double t1) { if (Math.Abs(d) < 1e-9) return o >= lo && o <= hi; double a = (lo - o) / d, b = (hi - o) / d; if (a > b) { double z = a; a = b; b = z; } t0 = Math.Max(t0, a); t1 = Math.Min(t1, b); return t0 <= t1; }
        static bool EnPlanta(double x, double y) { foreach (double[] c in Plantas) if ((c[0] - x) * (c[0] - x) + (c[1] - y) * (c[1] - y) < 34 * 34) return true; return false; }
        static double Dif(double a) { while (a > Math.PI) a -= Math.PI * 2; while (a < -Math.PI) a += Math.PI * 2; return a; }
        static bool Ve(Pe q, double qx, double qy, double qa, double x, double y, double mA, double mD) { double dx = x - qx, dy = y - qy, d = Math.Sqrt(dx * dx + dy * dy); if (d > Alc + mD) return false; if (d > 30 + mD * 0.4 && Math.Abs(Dif(Math.Atan2(dy, dx) - qa)) > Ang + mA) return false; return Rayo(qx, qy, Math.Atan2(dy, dx), d) >= d - 1; }
        static void Avanza(Pe q, double dt)
        {
            q.t += dt; if (q.fijo) { q.a = q.giro + Math.Sin(q.t * 0.85) * q.amp; return; } double tx = q.ida ? q.x2 : q.x1, ty = q.ida ? q.y2 : q.y1, dx = tx - q.x, dy = ty - q.y, d = Math.Sqrt(dx * dx + dy * dy); double obj = d > 1 ? Math.Atan2(dy, dx) : q.a, df = Dif(obj - q.a);
            if (q.espera > 0) { q.espera -= dt; return; } if (Math.Abs(df) > 0.08) { q.a += Math.Sign(df) * Math.Min(Math.Abs(df), 2.6 * dt); return; } if (d < q.v * dt + 1) { q.ida = !q.ida; q.espera = 0.7; return; } q.x += dx / d * q.v * dt; q.y += dy / d * q.v * dt;
        }
        static void Choca(ref double x, ref double y) { y = Math.Max(Y0 + 14, Math.Min(Y1 - 18, y)); foreach (double[] c in Cols) { double nx = Math.Max(c[0] - RC, Math.Min(c[0] + RC, x)), ny = Math.Max(c[1] - RC, Math.Min(c[1] + RC, y)), dx = x - nx, dy = y - ny, d = Math.Sqrt(dx * dx + dy * dy); if (d >= 17) continue; if (d < 0.01) { x = c[0] - RC - 17; continue; } x = nx + dx / d * 17; y = ny + dy / d * 17; } }
        protected override void Tick(double dt)
        {
            T += dt; if (foto > 0) { foto -= dt; if (foto <= 0) { if (vidas <= 0) { End(false); return; } Coloca(); } return; } foreach (Pe q in pes) Avanza(q, dt);
            double mx = 0, my = 0; if (In.Down(Key.A, Key.Left)) mx--; if (In.Down(Key.D, Key.Right)) mx++; if (In.Down(Key.W, Key.Up)) my--; if (In.Down(Key.S, Key.Down)) my++; double m = Math.Sqrt(mx * mx + my * my); mueve = m > 0;
            if (mueve) { double old = step; if (mx != 0) face = mx; px += mx / m * VJ * dt; py += my / m * VJ * dt; px = Math.Max(30, px); Choca(ref px, ref py); step += dt * 13; if ((int)(old / 3.14) != (int)(step / 3.14)) Audio.Play("paso", 0.35); rastro.Insert(0, new[] { px, py }); if (rastro.Count > 60) rastro.RemoveAt(60); }
            bool visto = false; if (!EnPlanta(px, py)) foreach (Pe q in pes) if (Ve(q, q.x, q.y, q.a, px, py, 0, 0)) { double d = Math.Sqrt((px - q.x) * (px - q.x) + (py - q.y) * (py - q.y)); if (alerta == 0) Audio.Play("tic", 0.9, 1.4); alerta += dt * (d < 110 ? 4.2 : 2.3); visto = true; break; } if (!visto) alerta = Math.Max(0, alerta - dt * 1.4);
            if (alerta >= 1) { vidas--; foto = 1.3; Audio.Play("alerta"); return; } for (int i = punto + 1; i < Puntos.Length; i++) if (px > Puntos[i]) { punto = i; Audio.Play("acierto"); } if (px > Largo - 70) { End(true); return; }
            double c = Math.Max(0, Math.Min(Largo - 1280, px - 480)); cam += (c - cam) * Math.Min(1, dt * 5);
        }
        protected override void DrawGame()
        {
            D.Rect(-40, -40, 1360, 800, 0, "#1c1230"); D.Push(-cam, 0); Suelo();
            foreach (Pe q in pes) if (q.x > cam - 280 && q.x < cam + 1560) Foco(q);
            foreach (double[] c in Cols) { D.Rect(c[0] - RC + 6, c[1] - RC + 10, RC * 2, RC * 2, 8, "#55000000"); D.Rect(c[0] - RC, c[1] - RC, RC * 2, RC * 2, 8, "#d8bfa8", D.Ink, 5); D.Oval(c[0], c[1], 25, 25, "#f0dcc4", D.Ink, 4); D.Oval(c[0], c[1], 13, 13, "#c9a888"); }
            bool oculto = EnPlanta(px, py); List<KeyValuePair<double, Action>> ord = new List<KeyValuePair<double, Action>>(); double[] seg = rastro[Math.Min(rastro.Count - 1, 15)]; bool ocT = EnPlanta(seg[0], seg[1]);
            ord.Add(new KeyValuePair<double, Action>(seg[1] - 1, delegate { D.Oval(seg[0], seg[1] + 14, 20, 7, "#55000000"); if (ocT) D.Alpha(0.6); Art.DrawChibi(p.Tu, foto > 0 ? 't' : 's', seg[0], seg[1] - 22, 0.86, 0, mueve ? step : 0); if (ocT) D.Pop(); }));
            ord.Add(new KeyValuePair<double, Action>(py, delegate { D.Oval(px, py + 16, 21, 7, "#55000000"); if (oculto) D.Alpha(0.6); D.Push(px, py - 22 - (mueve ? Math.Abs(Math.Sin(step)) * 4 : 0), face, 1); Art.DrawChibi(p.Yo, foto > 0 ? 's' : alerta > 0 ? 'e' : 'n', 0, 0, 0.92, 0, mueve ? step : 0); D.Pop(); if (oculto) D.Pop(); }));
            foreach (Pe q in pes) { Pe z = q; ord.Add(new KeyValuePair<double, Action>(q.y, delegate { Prensa(z); })); } foreach (double[] c in Plantas) { double[] z = c; ord.Add(new KeyValuePair<double, Action>(c[1] + 14, delegate { Planta(z[0], z[1]); })); } foreach (KeyValuePair<double, Action> a in ord.OrderBy(o => o.Key)) a.Value();
            if (alerta > 0) { D.Oval(px, py - 92, 19, 19, "#cc1c1228", D.Ink, 4); D.Rect(px - 5, py - 78 - 26 * alerta, 10, 26 * alerta, 3, "#ff5a5a"); D.Out("!", px, py - 110, 26, "#ffffff", D.Ink, 3); } if (oculto) D.Text("Eres una planta", px, py - 104, 17, "#c8ffd0", 1, D.Body, true); D.Pop();
            D.Rect(20, 14, 220, 46, 18, "#e82b1c3d", D.Ink, 4); D.Text("Vidas", 40, 24, 20, "#ffe9b8", 0, D.Body, true); for (int i = 0; i < 3; i++) D.Heart(130 + i * 34, 38, 1.4, i < vidas ? "#ff5f8f" : "#4a3a5c", D.Ink, 3);
            D.Rect(440, 26, 400, 14, 7, "#3b2a4a", D.Ink, 4); D.Rect(440, 26, 400 * Math.Min(1, px / (Largo - 70)), 14, 7, "#8ff0a8"); foreach (double x in Puntos.Skip(1)) D.Oval(440 + 400 * x / Largo, 33, 8, 8, px > x ? "#ffd36b" : "#6a5a80", D.Ink, 3); D.Heart(440 + 400 * Math.Min(1, px / (Largo - 70)), 33, 1.5, "#ff5f8f", D.Ink, 3);
            if (foto > 0) { D.Rect(-10, -10, 1300, 740, 0, D.A("#ffffff", Math.Min(1, Math.Max(0, (foto - 0.7) * 2)))); if (foto < 1) D.Out("¡PILLADOS!", 640, 300, 72, "#ff8fa3", D.Ink, 8); }
        }
        static void Suelo()
        {
            Cache.Draw("pasilloA", 0, 0, 1350, 720, delegate { Trozo(0); }); Cache.Draw("pasilloB", 1350, 0, 1350, 720, delegate { Trozo(1); });
        }
        static void Trozo(int n)
        {
            D.Rect(0, 0, 1350, 720, 0, "#5a4a72"); for (int i = 0; i < 17; i++) for (int j = 0; j < 7; j++) D.Rect(i * 80, 120 + j * 80, 80, 80, 0, (i + j + n) % 2 == 0 ? "#64527e" : "#584770"); D.Rect(-10, 290, 1370, 190, 0, "#a83c56", D.Ink, 5); D.Rect(0, 304, 1350, 8, 0, "#e8b93a"); D.Rect(0, 458, 1350, 8, 0, "#e8b93a"); for (int i = 0; i < 14; i++) D.Heart(50 + i * 98, 385, 1.6, "#33ffffff");
            D.Rect(-10, -10, 1380, 130, 0, "#7a5a78", D.Ink, 5); D.Rect(-10, 108, 1380, 16, 0, "#e8c878", D.Ink, 4); D.Rect(-10, 662, 1380, 80, 0, "#4a3658", D.Ink, 5); D.Rect(-10, 658, 1380, 12, 0, "#e8c878", D.Ink, 4);
            for (int i = 0; i < 5; i++) { double x = 60 + i * 270; if (i % 2 == n) { D.Rect(x, 14, 90, 92, 6, "#7a4a38", D.Ink, 4.5); D.Oval(x + 74, 62, 5, 5, "#e8b93a", D.Ink, 2.5); } else { D.Rect(x, 20, 110, 72, 4, "#c9963a", D.Ink, 4); D.Rect(x + 9, 29, 92, 54, 2, i % 3 == 0 ? "#3a4a72" : "#5a3a4a", D.Ink, 3); D.Oval(x + 55, 52, 12, 14, "#55ffffff"); D.Path(string.Format(CultureInfo.InvariantCulture, "M{0},83 C{0},62 {1},62 {1},83 Z", x + 32, x + 78), "#55ffffff"); } }
            if (n == 1) { D.Rect(1262, 290, 80, 190, 6, "#3fa66b", D.Ink, 6); D.Oval(1278, 385, 6, 6, "#e8b93a", D.Ink, 3); D.Push(1306, 385, 1, 1, 90); D.Text("DESPACHOS", 0, -14, 22, "#ffffff", 1, D.Body, true); D.Pop(); D.OvalB(1300, 385, 170, 170, D.Radial("#667cff8a", "#007cff8a")); }
            D.Rect(0, 120, 1350, 540, 0, "#331a1240");
        }
        void Foco(Pe q)
        {
            StreamGeometry g = new StreamGeometry(); using (StreamGeometryContext c = g.Open()) { c.BeginFigure(new System.Windows.Point(q.x, q.y), true, true); for (int i = 0; i <= 26; i++) { double a = q.a - Ang + Ang * 2 * i / 26, d = Rayo(q.x, q.y, a, Alc); c.LineTo(new System.Windows.Point(q.x + Math.Cos(a) * d, q.y + Math.Sin(a) * d), true, false); } } g.Freeze();
            bool me = alerta > 0 && Ve(q, q.x, q.y, q.a, px, py, 0, 0); D.dc.DrawGeometry(D.B(me ? "#77ff6a5a" : "#66ffe27a"), D.P(me ? "#ffff6a5a" : "#aaffe9a0", 2.5), g);
        }
        static void Prensa(Pe q)
        {
            double s = Math.Cos(q.a) < -0.1 ? -1 : 1, w = q.fijo || q.espera > 0 ? 0 : Math.Sin(q.t * 10) * 3; D.Oval(q.x, q.y + 18, 22, 8, "#55000000"); D.Push(q.x, q.y - 16, s, 1); D.Oval(-8, 32 + w, 7, 5, "#e8a03a", D.Ink, 3); D.Oval(8, 32 - w, 7, 5, "#e8a03a", D.Ink, 3); D.Path("M-19,30 C-22,6 -12,-4 0,-4 C12,-4 22,6 19,30 Z", "#b89a6a", D.Ink, 4); D.Line(0, 0, 0, 28, D.Ink, 3); D.Oval(0, -18, 19, 18, "#2f2c3e", D.Ink, 4); D.Oval(4, -13, 12, 11, "#ffffff"); D.Oval(7, -20, 5, 5.5, "#ffffff", D.Ink, 2.5); D.Oval(8.5, -19, 2, 2.6, D.Ink); D.Path("M14,-18 L31,-11 L13,-7 Z", "#e8a03a", D.Ink, 3); D.Path("M-21,-28 L21,-28 L14,-34 L11,-46 L-11,-46 L-14,-34 Z", "#6a5a4a", D.Ink, 3.5); D.Rect(-5, -42, 14, 10, 1, "#ffffff", D.Ink, 2); D.Rect(10, 6, 24, 17, 4, "#3a3450", D.Ink, 3); D.Oval(24, 14, 6, 6, "#8fd8ff", D.Ink, 2.5); D.Pop();
        }
        static void Planta(double x, double y)
        {
            D.Oval(x, y + 28, 32, 9, "#55000000"); D.Path(string.Format(CultureInfo.InvariantCulture, "M{0},{2} L{1},{2} L{3},{4} L{5},{4} Z", x - 24, x + 24, y + 2, x + 17, y + 32, x - 17), "#c9783f", D.Ink, 4); D.Rect(x - 28, y - 4, 56, 12, 4, "#d8894a", D.Ink, 4); for (int i = 0; i < 7; i++) { D.Push(x, y, 1, 1, -72 + i * 24); D.Path("M0,0 C-15,-22 -13,-50 0,-66 C13,-50 15,-22 0,0 Z", i % 2 == 0 ? "#4fae54" : "#3f9447", D.Ink, 3.5); D.Line(0, -8, 0, -48, "#66ffffff", 2); D.Pop(); }
        }
        // Piloto de prueba: mira unos instantes hacia delante y elige el paso seguro que más avanza
        double botEspera;
        protected override void Play(double dt)
        {
            botEspera -= dt; if (botEspera > 0) return; botEspera = 0.1; double best = -1e9; int bx = 0, by = 0;
            for (int ix = -1; ix <= 1; ix++) for (int iy = -1; iy <= 1; iy++)
                {
                    double m = Math.Max(1, Math.Sqrt(ix * ix + iy * iy)), x = px, y = py, riesgo = 0; List<Pe> cp = pes.Select(q => Copia(q)).ToList();
                    for (int k = 1; k <= 14; k++) { double h = 0.08; foreach (Pe q in cp) Avanza(q, h); if (k <= 6) { x += ix / m * VJ * h; y += iy / m * VJ * h; Choca(ref x, ref y); } if (EnPlanta(x, y)) continue; foreach (Pe q in cp) if (Ve(q, q.x, q.y, q.a, x, y, 0.12, 22)) riesgo += 30 - k; }
                    double yo = 385; foreach (double[] c in Cols) if (c[0] > px - 20 && c[0] < px + 190 && Math.Abs(c[1] - py) < 62) { yo = c[1] > 385 ? 385 : c[1] < 385 ? 385 : (py < 385 ? 290 : 480); }
                    double v = (x - px) * 1.0 - riesgo * 9 - Math.Abs(y - yo) * 0.25 + (EnPlanta(x, y) ? 8 : 0) + R.NextDouble() * 6; if (v > best) { best = v; bx = ix; by = iy; }
                }
            Pon(Key.A, bx < 0); Pon(Key.D, bx > 0); Pon(Key.W, by < 0); Pon(Key.S, by > 0);
        }
        static Pe Copia(Pe q) { Pe c = new Pe(); c.x1 = q.x1; c.y1 = q.y1; c.x2 = q.x2; c.y2 = q.y2; c.v = q.v; c.x = q.x; c.y = q.y; c.a = q.a; c.giro = q.giro; c.espera = q.espera; c.amp = q.amp; c.t = q.t; c.ida = q.ida; c.fijo = q.fijo; return c; }
        static void Pon(Key k, bool on) { if (on) In.KeyDown(k); else In.KeyUp(k); }
    }
}
