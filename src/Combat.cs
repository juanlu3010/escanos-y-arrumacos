using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;

namespace Arrumacos
{
    // Base común de los minijuegos: instrucciones, partida, resultado, repetir o seguir.
    public abstract class Mini : Scene
    {
        public Partida p; public Action<bool> Done = delegate { }; protected int phase; protected bool won; protected double phT; protected int intentos;
        public const double AnchoAyuda = 780; public static bool BotPierde; public abstract string Titulo { get; } public abstract string Musica { get; } public abstract string[] Ayuda { get; }
        public override bool CanPause { get { return true; } }
        public virtual bool HideCursor { get { return false; } }
        protected abstract void Reset(); protected abstract void Tick(double dt); protected abstract void DrawGame();
        protected virtual string PerderTexto { get { return "Se te ha resistido por poco. ¿Otra ronda?"; } }
        protected virtual string GanarTexto { get { return "Tu pareja te mira con otros ojos."; } }
        public int Phase { get { return phase; } } public bool Won { get { return won; } }
        public override void Enter() { phase = 0; phT = 0; Audio.Music(Musica); Reset(); }
        protected virtual void Begin() { phase = 1; phT = 0; }
        protected void End(bool w) { if (phase != 1) return; phase = 2; phT = 0; won = w; Audio.Play(w ? "gana" : "pierde"); In.Eat(); }
        public override void Update(double dt) { phT += dt; if (phase == 1) Tick(dt); }
        public override void Draw()
        {
            DrawGame();
            if (phase == 0)
            {
                double h = 210 + Ayuda.Length * 36; double y = 360 - h / 2; D.Dim(0.55); UI.Panel(230, y, 820, h); D.Out(Titulo, 640, y + 18, 42, "#ffd36b", D.Ink, 5);
                for (int i = 0; i < Ayuda.Length; i++) D.Text(Ayuda[i], 640 - AnchoAyuda / 2, y + 92 + i * 36, 20, "#fff3e0", 1, D.Body, false, AnchoAyuda);
                if (UI.Button("¡Empezar!", 520, y + h - 82, 240, 56, "#3fa66b", 25) || In.Hit(Key.Enter)) { In.Eat(); Begin(); }
            }
            else if (phase == 2)
            {
                D.Dim(Math.Min(0.6, phT * 1.5)); if (phT < 0.45) return;
                UI.Panel(330, 200, 620, 320); D.Out(won ? "¡Superado!" : "¡Ay, no!", 640, 220, 50, won ? "#8ff0a8" : "#ff8fa3", D.Ink, 5);
                D.Text(won ? GanarTexto : PerderTexto, 370, 300, 21, "#fff3e0", 1, D.Body, false, 540);
                if (won)
                {
                    D.Text("+1 corazón de afinidad", 640, 362, 24, "#ffd36b", 1, D.Body, true); D.Heart(486, 378, 1.6, "#ff5f8f", D.Ink, 3);
                    if (UI.Button("Continuar", 510, 422, 260, 58, "#3fa66b", 24)) Done(true);
                }
                else
                {
                    if (UI.Button("Repetir", 372, 422, 250, 58, "#3fa66b", 24)) { intentos++; Retry(); }
                    if (UI.Button("Seguir sin el premio", 658, 422, 250, 58, "#8a5a9c", 20)) Done(false);
                }
            }
        }
        protected virtual void Retry() { Reset(); Begin(); }
        // Control automático para las pruebas
        protected abstract void Play(double dt);
        public override void Bot(double dt) { if (phase == 0 && phT > 0.4) Begin(); else if (phase == 1) { if (BotPierde && phT > 2) End(false); else Play(dt); } else if (phase == 2 && phT > 0.6) { if (won || BotPierde || intentos >= 2) Done(won); else { intentos++; Retry(); } } }
    }

    public class Mejora
    {
        public string nombre, desc, color, sig;
        static Mejora M(string n, string d, string c, string s) { Mejora m = new Mejora(); m.nombre = n; m.desc = d; m.color = c; m.sig = s; return m; }
        public static readonly Mejora[] Todas = {
            M("Zapatillas de mitin", "+15% de velocidad", "#4fb0e0", "VEL"), M("Discurso inflamado", "+30% de daño", "#e8553a", "DAÑO"), M("Lengua suelta", "+22% de cadencia", "#f0a030", "CAD"), M("Doble moral", "+1 corazón por disparo", "#ff6f9c", "+1"),
            M("Argumento punzante", "+1 enemigo atravesado", "#b07be0", "ATR"), M("Colchón electoral", "+25 de vida máxima", "#4fae54", "VID"), M("Cintura política", "-25% de recarga de voltereta", "#4fc0b0", "VOL"), M("Zasca certero", "+12% de crítico", "#f0cc3a", "CRIT") };
    }

    public class Combate : Mini
    {
        public const double AW = 1280, AH = 720;
        // Reglas del diseño
        public const double Vida = 100, Vel = 265, Dano = 10, Cad = 4.2, VBala = 620, Crit = 0.05, CritX = 2.5, RolT = 0.2, RolV = 850, RolInv = 0.32, RolCd = 1.6, Inv = 0.8;
        public static readonly double[] EVida = { 18, 26, 38, 85, 940, 2000 }, EVel = { 125, 85, 70, 58, 75, 80 }, EDano = { 12, 12, 12, 20, 24, 24 }, ERad = { 19, 23, 23, 31, 62, 66 };
        public const int MaxEn = 45, Olas = 5; public const double PChurro = 0.07, CuraChurro = 14, CuraOla = 10;

        class En { public int k, mode, n; public double x, y, hp, max, cd, t, ph, dx, dy, fl, face; public bool dead, half; }
        class Ba { public double x, y, vx, vy, t, dmg, r; public int pierce; public bool foe, crit; public List<En> hit; }
        class Pa { public double x, y, vx, vy, t, max, s; public string c, txt; public int k; }
        class Ch { public double x, y, t; }
        class On { public double x, y, r, max; public bool hit; }
        readonly List<En> ens = new List<En>(); readonly List<Ba> bas = new List<Ba>(); readonly List<Pa> pas = new List<Pa>(); readonly List<Ch> chs = new List<Ch>(); readonly List<On> ons = new List<On>(); readonly Queue<int> cola = new Queue<int>();
        double px, py, hp, inv, rol, rolCd, rdx, rdy, fire, shake, spawnT, T, banT, step, esp, cut; string ban; int ola, sub; int[] opts = new int[0]; bool moving; double face = 1; bool special; double bossDead = -1; double killT;
        // valores derivados de las mejoras
        double sVel, sDmg, sCad, sCrit, sRol, sMax; int sBal, sAtr;
        public readonly bool jefe; readonly Random R;
        public Combate(Partida p, bool jefe, int seed = -1) { this.p = p; this.jefe = jefe; R = seed >= 0 ? new Random(seed) : new Random(); }
        public override string Titulo { get { return jefe ? "ADA COLAU GIGACHAD" : "Rebelión en los despachos"; } }
        public override string Musica { get { return jefe ? "jefe" : "combate"; } }
        public override bool HideCursor { get { return phase == 1 && sub == 0; } }
        public override string[] Ayuda
        {
            get
            {
                List<string> l = new List<string> { "WASD: moverte      Ratón: apuntar y disparar corazones", "Espacio: voltereta (esquiva todo mientras ruedas)" };
                if (!jefe) l.Add("Aguanta 5 oleadas. Entre oleadas eliges una mejora."); else { l.Add("Cuando posa, viene la carga. ¡Apártate!"); l.Add(special ? "E o clic derecho: ataque especial de " + p.Tu.corto + " (" + p.Tu.ataque + ")" : "Con 7 corazones, " + p.Tu.corto + " te habría ayudado con un ataque especial."); }
                return l.ToArray();
            }
        }
        protected override string GanarTexto { get { return jefe ? "Ada Colau asiente despacio. Es la mayor muestra de respeto posible." : "Los recortes, recortados. Las mejoras se quedan contigo."; } }
        protected override string PerderTexto { get { return jefe ? "Te ha tumbado con una ceja. Puedes volver a intentarlo." : "Puedes repetir la oleada " + ola + " conservando tus mejoras."; } }
        public int Ola { get { return ola; } } public bool EnMejora { get { return sub == 1; } } public int Vivos { get { return ens.Count; } } public bool Corte { get { return cut > 0 && cut < 0.7; } } public double Hp { get { return hp; } } public double BossHp { get { En b = ens.FirstOrDefault(e => e.k >= 4); return b == null ? 0 : b.hp; } }

        void Stats()
        {
            int[] c = new int[8]; foreach (int m in p.mejoras) c[m]++;
            sVel = Vel * Math.Pow(1.15, c[0]); sDmg = Dano * Math.Pow(1.30, c[1]); sCad = Cad * Math.Pow(1.22, c[2]); sBal = 1 + c[3]; sAtr = c[4]; sMax = Vida + 25 * c[5]; sRol = RolCd * Math.Pow(0.75, c[6]); sCrit = Crit + 0.12 * c[7];
        }
        protected override void Reset()
        {
            special = jefe && p.cor >= 7; Stats(); hp = sMax; if (ola == 0) { if (!jefe && p.mejoras.Count >= Olas) p.mejoras.RemoveRange(Olas - 1, p.mejoras.Count - Olas + 1); ola = jefe ? 1 : Math.Min(Olas, p.mejoras.Count + 1); Stats(); hp = sMax; } StartOla();
        }
        void StartOla()
        {
            ens.Clear(); bas.Clear(); pas.Clear(); chs.Clear(); ons.Clear(); cola.Clear(); px = 640; py = jefe ? 560 : 400; inv = 1; rol = rolCd = fire = shake = 0; sub = 0; spawnT = 1.2; esp = 0.45; cut = 0; bossDead = -1; killT = 0;
            if (jefe) { En b = Make(5, 640, 170); b.cd = 1.8; ens.Add(b); ban = "ADA COLAU GIGACHAD"; banT = 2.4; return; }
            int n = 7 + 3 * ola;
            if (ola == Olas) { n = 7; En b = Make(4, 640, -70); b.cd = 2.4; ens.Add(b); }
            for (int i = 0; i < n; i++) cola.Enqueue(Tipo());
            ban = ola == Olas ? "¡EL GRAN TERTULIANO!" : "OLEADA " + ola; banT = 2.2;
        }
        int Tipo()
        {
            int[] w = { 10, ola >= 2 ? 6 : 0, ola >= 3 ? 5 : 0, ola >= 4 ? 3 : 0 }; int r = R.Next(w.Sum()); for (int i = 0; i < 4; i++) { if (r < w[i]) return i; r -= w[i]; } return 0;
        }
        En Make(int k, double x, double y) { En e = new En(); e.k = k; e.x = x; e.y = y; e.max = e.hp = EVida[k] * (k < 4 ? Math.Pow(1.13, ola - 1) : 1); e.ph = R.NextDouble() * 6; e.cd = k == 1 ? 1 + R.NextDouble() * 1.3 : 0.8 + R.NextDouble(); return e; }
        void Spawn(int k)
        {
            double x, y; int s = R.Next(4); if (s == 0) { x = -34; y = R.Next(60, 660); } else if (s == 1) { x = AW + 34; y = R.Next(60, 660); } else if (s == 2) { x = R.Next(60, 1220); y = -34; } else { x = R.Next(60, 1220); y = AH + 34; }
            ens.Add(Make(k, x, y));
        }
        void Shot(double x, double y, double a, double v, double dmg, double r = 9) { Ba b = new Ba(); b.x = x; b.y = y; b.vx = Math.Cos(a) * v; b.vy = Math.Sin(a) * v; b.dmg = dmg; b.foe = true; b.r = r; bas.Add(b); }
        void Ring(double x, double y, int n, double v, double dmg, double off) { for (int i = 0; i < n; i++) Shot(x, y, off + i * Math.PI * 2 / n, v, dmg, 10); Audio.Play("bala", 0.9, 0.7); }
        void Fan(En e, int n, double spread, double v) { double a = Math.Atan2(py - e.y, px - e.x); for (int i = 0; i < n; i++) Shot(e.x, e.y + 20, a + (i - (n - 1) / 2.0) * spread, v, EDano[e.k], 10); Audio.Play("bala"); }
        void Burst(double x, double y, int n, string c, double v, int kind = 0) { for (int i = 0; i < n && pas.Count < 260; i++) { double a = R.NextDouble() * 6.283, s = v * (0.3 + R.NextDouble()); Pa q = new Pa(); q.x = x; q.y = y; q.vx = Math.Cos(a) * s; q.vy = Math.Sin(a) * s; q.max = 0.35 + R.NextDouble() * 0.35; q.s = 3 + R.NextDouble() * 5; q.c = c; q.k = kind; pas.Add(q); } }
        void Txt(double x, double y, string s, string c, double size) { Pa q = new Pa(); q.x = x + R.Next(-10, 11); q.y = y; q.vy = -60; q.max = 0.7; q.s = size; q.c = c; q.txt = s; pas.Add(q); }
        void Hurt(double d)
        {
            if (inv > 0 || phase != 1 || bossDead >= 0) return; hp -= d; inv = Inv; shake = 0.35; Audio.Play("dano"); Burst(px, py, 14, "#ff4a6a", 240); Txt(px, py - 50, "-" + d, "#ff6a80", 26);
            if (hp <= 0) { hp = 0; Burst(px, py, 40, "#ff9ab8", 330, 1); End(false); }
        }
        void Hit(En e, double d, bool crit)
        {
            if (e.dead) return; e.hp -= d; e.fl = 0.09; Txt(e.x, e.y - ERad[e.k] - 14, ((int)Math.Round(d)).ToString(), crit ? "#ffe14a" : "#ffffff", crit ? 28 : 18); Audio.Play("golpe", crit ? 1 : 0.55, crit ? 1.3 : 0.9 + R.NextDouble() * 0.3);
            if (e.hp > 0) return; e.dead = true; Audio.Play("explota", e.k >= 4 ? 1 : 0.5, e.k >= 4 ? 0.6 : 1.1); Burst(e.x, e.y, e.k >= 4 ? 80 : 16, e.k == 0 ? "#e8553a" : e.k == 1 ? "#ffd36b" : e.k == 2 ? "#6f8fe0" : "#c8c8d0", e.k >= 4 ? 460 : 260, 1);
            if (e.k < 4 && R.NextDouble() < PChurro) { Ch c = new Ch(); c.x = Math.Max(40, Math.Min(AW - 40, e.x)); c.y = Math.Max(60, Math.Min(AH - 40, e.y)); chs.Add(c); }
            if (e.k == 5) { bossDead = 0; foreach (Ba b in bas) b.t = 99; ons.Clear(); shake = 1; }
            if (e.k == 4) { shake = 0.8; foreach (Ba b in bas) if (b.foe) b.t = 99; }
        }
        void Especial()
        {
            esp = 0; cut = 1.1; Audio.Play("especial");
        }
        protected override void Tick(double dt)
        {
            T += dt; if (banT > 0) banT -= dt; if (shake > 0) shake -= dt;
            foreach (Pa q in pas) { q.t += dt; q.x += q.vx * dt; q.y += q.vy * dt; if (q.txt == null) { q.vx *= 1 - 3 * dt; q.vy *= 1 - 3 * dt; } } pas.RemoveAll(q => q.t >= q.max);
            if (sub == 1) { for (int i = 0; i < opts.Length; i++) if (In.Hit((Key)((int)Key.D1 + i), (Key)((int)Key.NumPad1 + i))) Elige(i); return; }
            if (cut > 0)
            {
                cut -= dt; if (cut <= 0.35 && cut + dt > 0.35) { bas.RemoveAll(b => b.foe); ons.Clear(); shake = 0.7; foreach (En e in ens.ToList()) Hit(e, 170, true); hp = Math.Min(sMax, hp + 10); for (int i = 0; i < 60; i++) Burst(R.Next(100, 1180), R.Next(80, 660), 1, p.Tu.color, 240, 1); inv = Math.Max(inv, 1); foreach (En e in ens) if (e.k == 5) { e.mode = 0; e.cd = 1.3; } }
                return;
            }
            if (bossDead >= 0) { bossDead += dt; if (R.NextDouble() < 0.3) Burst(R.Next(300, 980), R.Next(100, 500), 6, "#ffd36b", 260, 1); if (bossDead > 2.2) End(true); return; }
            // --- jugador
            double mx = 0, my = 0; if (In.Down(Key.A, Key.Left)) mx--; if (In.Down(Key.D, Key.Right)) mx++; if (In.Down(Key.W, Key.Up)) my--; if (In.Down(Key.S, Key.Down)) my++;
            double ml = Math.Sqrt(mx * mx + my * my); if (ml > 0) { mx /= ml; my /= ml; } moving = ml > 0; if (inv > 0) inv -= dt; if (rolCd > 0) rolCd -= dt;
            double ax = In.M.X - px, ay = In.M.Y - (py - 14), al = Math.Max(1, Math.Sqrt(ax * ax + ay * ay)); if (Math.Abs(ax) > 6) face = ax < 0 ? -1 : 1;
            if (In.Hit(Key.Space) && rolCd <= 0 && rol <= 0) { rol = RolT; rolCd = sRol; inv = Math.Max(inv, RolInv); if (ml > 0) { rdx = mx; rdy = my; } else { rdx = ax / al; rdy = ay / al; } Audio.Play("voltereta"); Burst(px, py + 24, 8, "#e8dcf5", 130); }
            if (rol > 0) { rol -= dt; px += rdx * RolV * dt; py += rdy * RolV * dt; } else { px += mx * sVel * dt; py += my * sVel * dt; if (moving) step += dt * 15; }
            px = Math.Max(26, Math.Min(AW - 26, px)); py = Math.Max(76, Math.Min(AH - 62, py));
            if (fire > 0) fire -= dt;
            if (In.MDown && fire <= 0 && rol <= 0)
            {
                fire = 1 / sCad; double a = Math.Atan2(ay, ax); for (int i = 0; i < sBal; i++) { double b = a + (i - (sBal - 1) / 2.0) * 0.15; Ba q = new Ba(); q.x = px + Math.Cos(b) * 22; q.y = py - 14 + Math.Sin(b) * 22; q.vx = Math.Cos(b) * VBala; q.vy = Math.Sin(b) * VBala; q.crit = R.NextDouble() < sCrit; q.dmg = sDmg * (q.crit ? CritX : 1); q.pierce = sAtr; q.r = 9; q.hit = new List<En>(); bas.Add(q); }
                Audio.Play("disparo", 0.4, 0.92 + R.NextDouble() * 0.16);
            }
            if (special) { esp = Math.Min(1, esp + dt / 18); if (esp >= 1 && (In.Hit(Key.E) || In.RHit)) { Especial(); return; } }
            // --- aparición
            if (cola.Count > 0) { spawnT -= dt; if (spawnT <= 0 && ens.Count < MaxEn) { Spawn(cola.Dequeue()); spawnT = ola == Olas ? 2.0 : Math.Max(0.35, 0.95 - ola * 0.12); } }
            // --- enemigos
            for (int i = 0; i < ens.Count; i++) { Enemy(ens[i], dt); if (phase != 1) return; }
            for (int i = 0; i < ens.Count; i++) for (int j = i + 1; j < ens.Count; j++)
                {
                    En a = ens[i], b = ens[j]; double dx = b.x - a.x, dy = b.y - a.y, m = (ERad[a.k] + ERad[b.k]) * 0.85, d2 = dx * dx + dy * dy; if (d2 >= m * m || d2 < 0.01) continue;
                    double d = Math.Sqrt(d2), push = (m - d) / 2; dx /= d; dy /= d; if (a.k < 4) { a.x -= dx * push; a.y -= dy * push; } if (b.k < 4) { b.x += dx * push; b.y += dy * push; }
                }
            foreach (En e in ens) if (!e.dead) { double dx = e.x - px, dy = e.y - py, m = ERad[e.k] * 0.9 + 13; if (dx * dx + dy * dy < m * m) { Hurt(EDano[e.k]); if (phase != 1) return; } }
            // --- balas
            foreach (Ba b in bas)
            {
                b.x += b.vx * dt; b.y += b.vy * dt; b.t += dt; if (b.x < -40 || b.x > AW + 40 || b.y < -40 || b.y > AH + 40) { b.t = 99; continue; }
                if (b.foe) { double dx = b.x - px, dy = b.y - py; if (dx * dx + dy * dy < (b.r + 12) * (b.r + 12) && inv <= 0) { b.t = 99; Hurt(b.dmg); if (phase != 1) return; } }
                else foreach (En e in ens)
                    {
                        if (e.dead || b.hit.Contains(e)) continue; double dx = b.x - e.x, dy = b.y - e.y, m = ERad[e.k] + b.r; if (dx * dx + dy * dy >= m * m) continue;
                        b.hit.Add(e); Hit(e, b.dmg, b.crit); Burst(b.x, b.y, 4, "#ff8fb0", 150, 1); if (b.pierce-- <= 0) { b.t = 99; break; }
                    }
            }
            bas.RemoveAll(b => b.t > 8); ens.RemoveAll(e => e.dead);
            foreach (On o in ons) { o.r += 430 * dt; double d = Math.Sqrt((px - o.x) * (px - o.x) + (py - o.y) * (py - o.y)); if (!o.hit && Math.Abs(d - o.r) < 22) { if (inv <= 0) { o.hit = true; Hurt(24); if (phase != 1) return; } } } ons.RemoveAll(o => o.r > o.max);
            foreach (Ch c in chs) { c.t += dt; double dx = c.x - px, dy = c.y - py; if (dx * dx + dy * dy < 42 * 42) { c.t = 99; hp = Math.Min(sMax, hp + CuraChurro); Audio.Play("cura"); Txt(px, py - 50, "+" + CuraChurro, "#8ff0a8", 24); } } chs.RemoveAll(c => c.t > 12);
            // --- fin de oleada
            if (!jefe && ens.Count == 0 && cola.Count == 0)
            {
                killT += dt; if (killT < 0.9) return; hp = Math.Min(sMax, hp + CuraOla); bas.Clear(); sub = 1; opts = Enumerable.Range(0, 8).OrderBy(x => R.Next()).Take(3).ToArray(); Audio.Play("mejora"); UI.Reset(); In.Eat();
            }
        }
        void Elige(int i)
        {
            int m = opts[i]; p.mejoras.Add(m); double old = sMax; Stats(); hp = Math.Min(sMax, hp + (sMax - old)); Audio.Play("corazon"); if (!p.replay) p.Guardar();
            if (ola >= Olas) { sub = 0; End(true); } else { ola++; double h = hp; StartOla(); hp = h; }
        }
        void Enemy(En e, double dt)
        {
            if (e.fl > 0) e.fl -= dt; e.t += dt; e.cd -= dt; double dx = px - e.x, dy = py - e.y, d = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), ux = dx / d, uy = dy / d, v = EVel[e.k]; e.face = dx < 0 ? -1 : 1;
            switch (e.k)
            {
                case 0: { double a = Math.Sin(e.t * 5 + e.ph) * 0.95, c = Math.Cos(a), s = Math.Sin(a); e.x += (ux * c - uy * s) * v * dt; e.y += (ux * s + uy * c) * v * dt; break; }
                case 1:
                    {
                        double k = d > 330 ? 1 : d < 250 ? -1 : 0, side = Math.Sin(e.ph) > 0 ? 0.6 : -0.6; e.x += (ux * k - uy * side * (k == 0 ? 1 : 0.3)) * v * dt; e.y += (uy * k + ux * side * (k == 0 ? 1 : 0.3)) * v * dt;
                        if (e.x > 0 && e.x < AW && e.y > 0 && e.y < AH) { e.x = Math.Max(30, Math.Min(AW - 30, e.x)); e.y = Math.Max(50, Math.Min(AH - 30, e.y)); }
                        if (e.cd <= 0 && e.x > -10 && e.x < AW + 10 && e.y > -10 && e.y < AH + 10) { e.cd = 2.3; Shot(e.x, e.y, Math.Atan2(dy, dx), 235, EDano[1]); Audio.Play("bala", 0.6, 1.3); } break;
                    }
                case 2:
                    if (e.mode == 0) { e.x += ux * v * dt; e.y += uy * v * dt; if (d < 330 && e.cd <= 0) { e.mode = 1; e.cd = 0.6; } }
                    else if (e.mode == 1) { if (e.cd <= 0) { e.mode = 2; e.cd = 0.62; e.dx = ux; e.dy = uy; Audio.Play("voltereta", 0.6, 0.7); } }
                    else { e.x += e.dx * 560 * dt; e.y += e.dy * 560 * dt; e.x = Math.Max(20, Math.Min(AW - 20, e.x)); e.y = Math.Max(40, Math.Min(AH - 20, e.y)); if (e.cd <= 0) { e.mode = 0; e.cd = 1.9; } } break;
                case 3: e.x += ux * v * dt; e.y += uy * v * dt; break;
                case 4:
                    {
                        if (d > 150) { e.x += ux * v * dt; e.y += uy * v * dt; } double q = e.hp < e.max / 2 ? 0.58 : 1; if (!e.half && e.hp < e.max / 2) { e.half = true; ban = "¡PUBLICIDAD NO, MÁS TERTULIA!"; banT = 1.6; }
                        if (e.cd <= 0) { if (e.mode < 2) { Fan(e, 5, 0.2, 260); e.cd = 0.75 * q; e.mode++; } else { Ring(e.x, e.y, 14, 220, EDano[4], R.NextDouble()); e.mode = 0; e.cd = 1.9 * q; } } break;
                    }
                case 5:
                    {
                        bool f2 = e.hp <= e.max / 2; if (f2 && !e.half) { e.half = true; ban = "FASE 2: LA CEJA SE LEVANTA"; banT = 1.8; e.mode = 3; e.cd = 0.85; Audio.Play("pose"); }
                        if (e.mode == 0) { e.x += ux * v * dt; e.y += uy * v * dt; if (e.cd <= 0) { if (f2 && ++e.n % 2 == 0) { e.mode = 3; e.cd = 0.85; } else { e.mode = 1; e.cd = 0.75; } Audio.Play("pose"); } }
                        else if (e.mode == 1) { if (e.cd > 0.12) { e.dx = ux; e.dy = uy; } if (e.cd <= 0) { e.mode = 2; e.cd = 0.8; Audio.Play("carga"); } }
                        else if (e.mode == 2)
                        {
                            e.x += e.dx * 640 * dt; e.y += e.dy * 640 * dt; bool wall = e.x < 70 || e.x > AW - 70 || e.y < 150 || e.y > AH - 150; e.x = Math.Max(70, Math.Min(AW - 70, e.x)); e.y = Math.Max(150, Math.Min(AH - 150, e.y)); if (R.NextDouble() < 0.5) Burst(e.x, e.y + 50, 1, "#cfc6d8", 90);
                            if (wall || e.cd <= 0) { Ring(e.x, e.y, f2 ? 22 : 15, 230, EDano[5], R.NextDouble()); shake = 0.4; e.mode = 0; e.cd = f2 ? 1.1 : 2.1; }
                        }
                        else if (e.cd <= 0) { On o = new On(); o.x = e.x; o.y = e.y; o.r = 40; o.max = 1300; ons.Add(o); Audio.Play("onda"); shake = 0.5; e.mode = 0; e.cd = 1.0; } break;
                    }
            }
        }
        // ------------------------------------------------------------ Dibujo
        protected override void DrawGame()
        {
            double ox = 0, oy = 0; if (shake > 0) { ox = Math.Sin(T * 91) * shake * 16; oy = Math.Cos(T * 77) * shake * 14; } D.Push(ox, oy); Fondos.Draw(jefe ? "arenajefe" : "arena");
            foreach (On o in ons) { D.Oval(o.x, o.y, o.r, o.r, null, "#99ffd36b", 26); D.Oval(o.x, o.y, o.r, o.r, null, "#ffffff", 5); }
            foreach (Ch c in chs) { if (c.t > 9 && (int)(c.t * 8) % 2 == 0) continue; D.Push(c.x, c.y + Math.Sin(T * 4 + c.x) * 4); D.Oval(0, 18, 20, 6, "#44000000"); D.Limb("M-14,8 C-24,-18 22,-24 12,2 C8,14 -4,8 2,-2", 9, "#e8a24a", 3); D.Path("M-13,4 C-20,-14 14,-20 10,-2", null, "#f7cf8a", 3); D.Pop(); }
            bool drawn = false;
            foreach (En e in ens.OrderBy(z => z.y)) { if (!drawn && e.y > py) { DrawPlayer(); drawn = true; } DrawEn(e); }
            if (!drawn) DrawPlayer();
            foreach (Ba b in bas)
            {
                if (b.foe) { D.Oval(b.x, b.y, b.r + 2.5, b.r + 2.5, "#3a0f22"); D.Oval(b.x, b.y, b.r, b.r, "#ff8a2a"); D.Oval(b.x - 1, b.y - 1, b.r * 0.55, b.r * 0.55, "#fff1b8"); }
                else D.Heart(b.x, b.y, b.crit ? 1.7 : 1.25, b.crit ? "#ffe14a" : "#ff5f92", D.Ink, 2.5, Math.Atan2(b.vy, b.vx) * 57.3 + 90);
            }
            foreach (Pa q in pas)
            {
                double a = 1 - q.t / q.max; if (q.txt != null) D.Out(q.txt, q.x, q.y, q.s, q.c, D.Ink, 3, 1, null, Math.Min(1, a * 2)); else if (q.k == 1) D.Heart(q.x, q.y, q.s * 0.16 * (0.4 + a), D.A(q.c, a)); else D.Oval(q.x, q.y, q.s * a, q.s * a, D.A(q.c, a));
            }
            D.Pop(); Hud(); if (cut > 0) CutIn(); if (sub == 1 && phase == 1) DrawMejoras();
            if (HideCursor && !Game.Paused) { double x = In.M.X, y = In.M.Y; D.Oval(x, y, 15, 15, null, D.Ink, 6); D.Oval(x, y, 15, 15, null, "#ffffff", 3); D.Heart(x, y, 0.75, "#ff5f92", D.Ink, 2); }
        }
        void DrawPlayer()
        {
            if (phase == 2 && !won) { D.Oval(px, py + 30, 26, 8, "#55000000"); Art.DrawChibi(p.Yo, 't', px, py + 8, 1, 82); return; }
            D.Oval(px, py + 40, 24, 8, "#55000000"); double rot = rol > 0 ? (1 - rol / RolT) * 360 * (rdx < 0 ? -1 : 1) : 0, bob = moving ? Math.Abs(Math.Sin(step)) * -4 : 0; bool blink = inv > 0 && inv < Inv && (int)(T * 18) % 2 == 0 && rol <= 0;
            if (blink) D.Alpha(0.45); D.Push(px, py + bob, face, 1); Art.DrawChibi(p.Yo, inv > 0.5 && phase == 1 && T > 1.2 ? 'e' : 'n', 0, 0, 1, rot * face, step); D.Pop(); if (blink) D.Pop();
        }
        void DrawEn(En e)
        {
            double r = ERad[e.k], sx = 0; if (e.k == 2 && e.mode == 1) sx = Math.Sin(T * 90) * 4; if (e.k >= 4 && (e.mode == 1 || e.mode == 3) && e.k == 5) sx = Math.Sin(T * 60) * 3;
            D.Oval(e.x, e.y + r * (e.k == 5 ? 1.86 : 1.15), r * 0.95, r * 0.3, "#55000000"); D.Push(e.x + sx, e.y); double bob = Math.Sin(e.t * 9 + e.ph);
            if (e.k == 5)
            {
                if (e.mode == 1) { D.Oval(0, 0, 105 + Math.Sin(T * 20) * 5, 105 + Math.Sin(T * 20) * 5, "#33ff4040", "#ff5050", 5); D.Push(0, 0, 1, 1, Math.Atan2(e.dy, e.dx) * 57.3); D.Path("M110,-26 L240,-26 L240,-48 L290,0 L240,48 L240,26 L110,26 Z", "#66ff5050"); D.Pop(); }
                if (e.mode == 3) { double k = 1 - e.cd / 0.85; D.Oval(0, 0, 80 + 60 * k, 80 + 60 * k, "#33ffd36b", "#ffd36b", 6); }
                double sc = e.mode == 3 ? 0.28 + 0.03 * (1 - e.cd / 0.85) : 0.27; if (e.fl > 0) { D.Push(0, -118 + bob * 2, sc, sc); Cache.Draw("colauW", -Art.CW / 2, 0, Art.CW, Art.CH, delegate { Art.Colau('n', 1); Art.Tinte(delegate { Art.Colau('n', 1); }, Art.CW, Art.CH, "#a0ffffff"); }); D.Pop(); } else Art.DrawColau(e.mode == 1 || e.mode == 3 ? 'c' : 'n', 0, 0, -118 + bob * 2, sc); 
                D.Pop(); return;
            }
            D.Push(0, bob * 2, e.k == 0 ? e.face : 1, 1, e.k == 2 && e.mode == 2 ? e.dx * 25 : e.k == 0 ? bob * 8 : 0); int fr = e.k == 0 ? (Math.Sin(e.t * 12) > 0 ? 1 : 0) : e.k == 4 ? (e.cd > 0.3 && e.mode > 0 ? 1 : 0) : 0;
            double s = r * 2.6; Action dib = delegate { D.Push(s, s); Sprites.Enemy(e.k, fr); D.Pop(); }; bool w = e.fl > 0; Cache.Draw("en" + e.k + fr + (w ? "w" : ""), -s, -s, s * 2, s * 2, delegate { dib(); if (w) Art.Tinte(dib, s * 2, s * 2, "#b0ffffff"); }); D.Pop();
            if (e.k == 1 && e.cd < 0.4 && e.cd > 0) D.Oval(0, -34, 5, 5, (int)(T * 20) % 2 == 0 ? "#ff3030" : "#ffd0d0"); if (e.k == 2 && e.mode == 1) D.Out("!", 0, -72, 34, "#ff5050", D.Ink, 4);
            if (e.k < 4 && e.hp < e.max) { D.Rect(-20, r + 12, 40, 6, 3, D.Ink); D.Rect(-19, r + 13, 38 * e.hp / e.max, 4, 2, "#ff6f8c"); } D.Pop();
        }
        void Hud() { bool tapa = py > 590 && phase == 1; if (tapa) D.Alpha(0.4); Abajo(); if (tapa) D.Pop(); Arriba(); }
        void Abajo()
        {
            D.Rect(20, 662, 300, 38, 16, "#cc1c1228", D.Ink, 3); D.Rect(62, 670, 246, 22, 9, "#4a2f4a"); D.Rect(62, 670, 246 * hp / sMax, 22, 9, hp < sMax * 0.3 ? "#ff4a5a" : "#ff6f9c"); D.Heart(42, 681, 1.5, "#ff5f8f", D.Ink, 3); D.Text(Math.Ceiling(hp) + " / " + sMax, 185, 670, 17, "#ffffff", 1, D.Body, true);
            double k = 1 - Math.Max(0, rolCd) / sRol; D.Rect(330, 662, 130, 38, 16, "#cc1c1228", D.Ink, 3); D.Rect(340, 688, 110 * k, 6, 3, k >= 1 ? "#6fe0d0" : "#6a6480"); D.Text("Voltereta", 395, 665, 15, k >= 1 ? "#c8fff4" : "#a49ab4", 1, D.Body, true);
            int n = 0; foreach (IGrouping<int, int> g in p.mejoras.GroupBy(m => m).OrderBy(g => g.Key)) { Mejora m = Mejora.Todas[g.Key]; double x = 1240 - n * 54; D.Rect(x - 25, 666, 48, 34, 9, m.color, D.Ink, 3); D.Text(m.sig, x - 1, 669, 14, "#ffffff", 1, D.Body, true); if (g.Count() > 1) D.Text("x" + g.Count(), x - 1, 683, 12, "#ffffff", 1, D.Body, true); n++; }
            if (special) { D.Rect(470, 662, 250, 38, 16, "#cc1c1228", D.Ink, 3); D.Rect(480, 688, 230 * esp, 6, 3, p.Tu.color); D.Text(esp >= 1 ? "E: " + p.Tu.ataque : p.Tu.corto + " se prepara…", 595, 665, 15, esp >= 1 && (int)(T * 5) % 2 == 0 ? "#ffd36b" : "#ffffff", 1, D.Body, true); }
        }
        void Arriba()
        {
            En b = ens.FirstOrDefault(e => e.k >= 4);
            if (b != null) { D.Rect(290, 20, 700, 30, 13, "#cc1c1228", D.Ink, 4); D.Rect(296, 26, 688 * Math.Max(0, b.hp) / b.max, 18, 8, b.hp < b.max / 2 ? "#ff7a2a" : "#e8455a"); D.Line(640, 24, 640, 46, "#66ffffff", 2); D.Out(b.k == 5 ? "ADA COLAU GIGACHAD" : "EL GRAN TERTULIANO", 640, 46, 21, "#ffffff", D.Ink, 4); }
            else if (!jefe) { D.Rect(540, 14, 200, 38, 16, "#cc1c1228", D.Ink, 3); D.Text("Oleada " + ola + "/5  ·  " + (ens.Count + cola.Count), 640, 20, 19, "#ffe9b8", 1, D.Body, true); }
            if (banT > 0 && phase == 1) { double a = Math.Min(1, banT * 2); D.Alpha(a); D.Rect(0, 300, 1280, 96, 0, "#b81c1228"); D.Out(ban, 640, 312, 52, "#ffd36b", D.Ink, 6); D.Pop(); }
        }
        void CutIn()
        {
            double k = Math.Min(1, (1.1 - cut) * 5), o = cut < 0.3 ? cut / 0.3 : 1; D.Alpha(o); D.Rect(0, 210, 1280, 250, 0, "#e01a1028"); D.Push((1 - k) * -700, 0); D.Path("M0,214 L1280,214 L1280,456 L0,456 Z", D.A(p.Tu.color, 0.55)); for (int i = 0; i < 12; i++) D.Line((i * 137 + T * 1400) % 1500 - 100, 225 + i * 19, (i * 137 + T * 1400) % 1500 + 60, 225 + i * 19, "#55ffffff", 3); D.ClipRect(0, 214, 1280, 242); Art.DrawHead(p.Tu, 'c', 0, 300, 345, 1.55); D.Pop(); D.Out(p.Tu.ataque.ToUpper(), 800, 300, p.Tu.ataque.Length > 22 ? 34 : 44, "#ffffff", D.Ink, 6); D.Pop(); D.Pop();
        }
        void DrawMejoras()
        {
            D.Dim(0.6); D.Out(ola >= Olas ? "¡El Gran Tertuliano se queda sin voz!" : "¡Oleada " + ola + " superada!", 640, 92, 42, "#ffd36b", D.Ink, 5); D.Text(ola >= Olas ? "Última mejora: te la llevas al jefe final" : "+10 de vida. Elige una mejora:", 640, 154, 23, "#fff3e0", 1, D.Body, true);
            for (int i = 0; i < opts.Length; i++)
            {
                Mejora m = Mejora.Todas[opts[i]]; double x = 180 + i * 320; bool hot; bool go = UI.Zone(x, 210, 280, 330, out hot); double y = hot ? 200 : 210; D.Rect(x, 218, 280, 330, 22, "#66000000"); D.Rect(x, y, 280, 330, 22, hot ? "#4a3264" : "#35234a", hot ? "#ffffff" : m.color, 5);
                D.Oval(x + 140, y + 98, 62, 62, m.color, D.Ink, 5); D.Oval(x + 124, y + 74, 20, 12, "#55ffffff"); D.Out(m.sig, x + 140, y + 76, 32, "#ffffff", D.Ink, 4); D.Text(m.nombre, x + 10, y + 182, 23, "#ffffff", 1, D.Body, true, 260); D.Text(m.desc, x + 20, y + 222, 20, "#ffe9b8", 1, D.Body, false, 240); D.Text("Tecla " + (i + 1), x + 140, y + 290, 16, "#b8a8cc", 1, D.Body, true);
                if (go) Elige(i);
            }
        }
        // ------------------------------------------------------------ Piloto automático (pruebas)
        protected override void Play(double dt)
        {
            if (sub == 1) { if (phT > 0) { int best = 0; int[] pref = { 5, 1, 0, 2, 4, 3, 6, 7 }; for (int i = 0; i < opts.Length; i++) if (Array.IndexOf(pref, opts[i]) < Array.IndexOf(pref, opts[best])) best = i; Elige(best); } return; }
            double fx = 0, fy = 0; foreach (En e in ens) { double dx = px - e.x, dy = py - e.y, d = Math.Max(20, Math.Sqrt(dx * dx + dy * dy)), w = (e.k >= 4 ? 260 : 150) / d; if (d < 330) { fx += dx / d * w * w; fy += dy / d * w * w; } }
            bool danger = false; foreach (Ba b in bas) if (b.foe) { double dx = px - b.x, dy = py - b.y, d = Math.Max(10, Math.Sqrt(dx * dx + dy * dy)); if (d < 170) { double v = Math.Sqrt(b.vx * b.vx + b.vy * b.vy), nx = -b.vy / v, ny = b.vx / v, s = dx * nx + dy * ny > 0 ? 1 : -1; if (dx * b.vx + dy * b.vy > 0) { fx += nx * s * 110 / d; fy += ny * s * 110 / d; if (d < 46) danger = true; } } }
            foreach (On o in ons) { double d = Math.Sqrt((px - o.x) * (px - o.x) + (py - o.y) * (py - o.y)); if (d - o.r < 70 && d > o.r) danger = true; }
            En cl = ens.OrderBy(e => (e.x - px) * (e.x - px) + (e.y - py) * (e.y - py) - (e.k >= 4 ? 9000 : 0)).FirstOrDefault(); foreach (En e in ens) if ((e.k == 5 || e.k == 2) && e.mode == 2) { double d = Math.Sqrt((px - e.x) * (px - e.x) + (py - e.y) * (py - e.y)); double nx = -e.dy, ny = e.dx, s = (px - e.x) * nx + (py - e.y) * ny > 0 ? 1 : -1; fx += nx * s * 3; fy += ny * s * 3; if (d < 170) danger = true; }
            fx += (640 - px) / 520; fy += (380 - py) / 300; Dir(Key.A, fx < -0.25); Dir(Key.D, fx > 0.25); Dir(Key.W, fy < -0.25); Dir(Key.S, fy > 0.25);
            if (cl != null) { In.M = new System.Windows.Point(cl.x, cl.y); In.MDown = true; } else In.MDown = false; if (danger && rolCd <= 0) { In.KeyUp(Key.Space); In.KeyDown(Key.Space); } if (special && esp >= 1) { In.KeyUp(Key.E); In.KeyDown(Key.E); }
        }
        static void Dir(Key k, bool on) { if (on) In.KeyDown(k); else In.KeyUp(k); }
        public void Simular(double dt) { Bot(dt); Update(dt); In.EndFrame(); }
    }

    public static class Sprites
    {
        const string K = D.Ink;
        static void F(string path, string fill, double w = 3.5) { D.Path(path, fill, K, w); }
        static void Angry(double x, double y, double s) { D.Push(x, y, s, s); foreach (int i in new[] { -1, 1 }) { D.Push(i * 8, 0, i, 1); D.Oval(0, 0, 6, 6.5, "#ffffff", K, 2.4); D.Oval(-1.5, 1, 2.6, 3, K); D.Path("M-8,-4 L8,-11", null, K, 3.6); D.Pop(); } D.Pop(); }
        public static void Enemy(int k, int fr)
        {
            switch (k)
            {
                case 0:
                    { double a = fr == 1 ? 38 : 13; foreach (int s in new[] { -1, 1 }) { D.Push(0, 0, s, 1); D.Push(0, 0, 1, 1, a); D.Path("M-2,2 L6,16", null, K, 9); D.Path("M-2,2 L6,16", null, "#e8453a", 4); D.Oval(-3 + 8, 27, 11, 12, null, K, 10); D.Oval(-3 + 8, 27, 11, 12, null, "#e8453a", 5); F("M-6,5 L-5,-34 L1,-48 L7,-30 L7,5 Z", "#c9d2de", 3.2); D.Path("M1,-42 L4,-28 L4,0", null, "#ffffff", 2.6); D.Pop(); D.Pop(); } D.Oval(0, 1, 13, 11, "#ffd36b", K, 3.2); Angry(0, 1, 0.62); break; }
                case 1:
                    F("M-10,16 L-18,36 L-12,36 L-3,18 Z M10,16 L18,36 L12,36 L3,18 Z", "#4a4658", 3); D.Rect(-24, -20, 48, 38, 9, "#5a6fa8", K, 3.5); D.Rect(-20, -16, 40, 10, 4, "#7f94cc"); D.Oval(0, 4, 13, 13, "#2a2438", K, 3.5); D.Oval(0, 4, 8, 8, "#8fd8ff"); D.Oval(-3, 1, 3, 3, "#ffffff"); D.Oval(-12, -28, 9, 9, "#3a3450", K, 3); D.Oval(10, -28, 9, 9, "#3a3450", K, 3); D.Path("M-18,-9 L-4,-4 M18,-9 L4,-4", null, K, 4); break;
                case 2:
                    F("M-9,-14 C-20,-34 20,-34 9,-14 L12,4 L-12,4 Z", "#b06a3a"); D.Oval(-3, -24, 4, 3, "#66ffffff"); D.Rect(-24, 2, 48, 18, 6, "#d8b080", K, 3.5); D.Rect(-26, 18, 52, 9, 3, "#4a5fc0", K, 3); Angry(0, -4, 1); D.Text("NO", 0, 3, 13, "#5a2a20", 1, D.Title, true); break;
                case 3:
                    F("M-26,34 C-34,2 -24,-8 -12,-10 L12,-10 C24,-8 34,2 26,34 Z", "#8a8a96", 4); F("M-9,-10 L9,-10 L0,8 Z", "#ffffff", 3); F("M-3,-6 L3,-6 L5,12 L0,18 L-5,12 Z", "#5a5a68", 2.5); D.Oval(0, -26, 18, 19, "#b4b4be", K, 4); D.Oval(-19, -30, 7, 8, "#b4b4be", K, 3.5); D.Oval(19, -30, 7, 8, "#b4b4be", K, 3.5); D.Rect(-15, -34, 13, 10, 3, "#33304a", K, 2.5); D.Rect(2, -34, 13, 10, 3, "#33304a", K, 2.5); D.Path("M-7,-15 L7,-15", null, K, 3); D.Rect(20, 14, 26, 20, 4, "#6b4a3a", K, 3.5); D.Path("M27,14 C27,6 39,6 39,14", null, K, 3); F("M-16,-42 C-8,-50 8,-50 16,-42 L10,-38 L-10,-38 Z", "#6a6a76", 3); break;
                case 4:
                    F("M-70,70 C-84,10 -50,-10 0,-10 C50,-10 84,10 70,70 Z", "#6a3a8c", 5); F("M-20,-10 L20,-10 L0,40 Z", "#ffffff", 4); F("M-7,2 L7,2 L10,36 L0,48 L-10,36 Z", "#ffd36b", 3.5); F("M-70,30 C-104,20 -110,54 -84,66 L-62,56 Z M70,30 C104,20 110,54 84,66 L62,56 Z", "#3fa66b", 5);
                    F("M-52,-40 C-56,-96 -20,-112 0,-112 C20,-112 56,-96 52,-40 C44,-6 -44,-6 -52,-40 Z", "#4fbf6a", 5); F("M-14,-110 C-26,-136 -8,-140 -4,-126 C-4,-146 14,-144 10,-124 C20,-136 30,-122 14,-108 Z", "#f0cc3a", 4); D.Oval(-24, -68, 17, 18, "#ffffff", K, 4); D.Oval(24, -68, 17, 18, "#ffffff", K, 4); D.Oval(-19, -65, 6, 7, K); D.Oval(19, -65, 6, 7, K); D.Path("M-44,-90 L-8,-80 M44,-90 L8,-80", null, K, 8);
                    if (fr == 1) { F("M-26,-52 C-14,-66 14,-66 26,-52 L16,-34 L-16,-34 Z", "#f08a3c", 4); F("M-18,-28 L18,-28 C16,-2 -16,-2 -18,-28 Z", "#8a2040", 4); F("M-16,-14 C-10,2 10,2 16,-14 L10,-10 L-10,-10 Z", "#d86a2c", 3.5); } else { F("M-26,-52 C-14,-66 14,-66 26,-52 L0,-14 Z", "#f08a3c", 4); D.Path("M-20,-42 L20,-42", null, K, 3.5); }
                    D.Path("M-54,-62 C-62,-126 62,-126 54,-62", null, K, 9); D.Path("M-54,-62 C-62,-126 62,-126 54,-62", null, "#4a4658", 4); D.Rect(-66, -74, 18, 30, 8, "#e8455a", K, 4); D.Rect(48, -74, 18, 30, 8, "#e8455a", K, 4); D.Path("M-56,-46 C-54,-28 -40,-24 -30,-24", null, K, 4); foreach (int x in new[] { -34, 0, 34 }) { D.Rect(x - 6, 52, 12, 34, 4, "#3a3450", K, 3); D.Oval(x, 48, 11, 12, "#8a86a4", K, 3.5); } break;
            }
        }
    }
}
