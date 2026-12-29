using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Arrumacos
{
    public class Personaje
    {
        public string id, nombre, corto, especie, lema, estilo, ataque, color, fur, luz, osc, iris, ropa, ropa2; public bool ella;
        public string O { get { return ella ? "a" : "o"; } }
    }

    public static class Elenco
    {
        public static readonly List<Personaje> Todos = new List<Personaje>();
        static void Add(string id, string nombre, string corto, bool ella, string especie, string lema, string estilo, string ataque, string color, string fur, string luz, string osc, string iris, string ropa, string ropa2)
        {
            Personaje p = new Personaje(); p.id = id; p.nombre = nombre; p.corto = corto; p.ella = ella; p.especie = especie; p.lema = lema; p.estilo = estilo; p.ataque = ataque; p.color = color; p.fur = fur; p.luz = luz; p.osc = osc; p.iris = iris; p.ropa = ropa; p.ropa2 = ropa2; Todos.Add(p);
        }
        static Elenco()
        {
            Add("sanchez", "Pedro Sánchez", "Sánchez", false, "Lobo", "«Resistir es seducir, y yo llevo años resistiendo.»", "Alto y presumido. Seductor, nunca se rinde.", "Aullido de resistencia", "#e0455a", "#8f9ab0", "#f3f3f7", "#59627d", "#4aa3d8", "#33406b", "#33406b");
            Add("feijoo", "Alberto Núñez Feijóo", "Feijóo", false, "Oso pardo", "«¿Que si me gustas? Depende. Pero depende mucho.»", "Tímido y prudente. Contesta «depende» hasta a la hora.", "Marejada gallega", "#3f8fd8", "#9c6b47", "#e2bf9b", "#6a4229", "#5a8f4a", "#7fa08a", "#2f5c8a");
            Add("abascal", "Santiago Abascal", "Abascal", false, "Toro", "«Yo no me sonrojo. Es el reflejo del chaleco.»", "Va de duro, pero se sonroja enseguida.", "Embestida con lazo", "#4fae54", "#7d5443", "#e0ae95", "#3a2620", "#b8762c", "#3f7a45", "#d8c49a");
            Add("alvise", "Alvise Pérez", "Alvise", false, "Zorro", "«Lo que siento por ti lo publico a las 22:00.»", "Misterioso y dramático. Todo es una exclusiva.", "Notificación masiva", "#b07be0", "#ec8a3f", "#fff3e4", "#5b2f22", "#8a5fd0", "#4a3a68", "#4a3a68");
            Add("iglesias", "Pablo Iglesias", "Iglesias", false, "Gato", "«El amor es un significante en disputa.»", "Intenso. Liga dando discursos.", "Asamblea infinita", "#9a5cc8", "#b08a66", "#f0dfca", "#6b4a35", "#7ab648", "#f4f1ea", "#4a628f");
            Add("vito", "Vito Quiles", "Vito", false, "Hurón", "«¿Una pregunta? ¿Dos? ¿Te gusto? ¿Tres?»", "Inquieto. Lo pregunta todo, y a la vez.", "Rueda de prensa sorpresa", "#f08a3c", "#eadabf", "#fffaf0", "#7d5c49", "#4f8fc0", "#c8434a", "#39405c");
            Add("rufian", "Gabriel Rufián", "Rufián", false, "Pantera negra", "«No es que me gustes. Es que el resto es peor.»", "Sarcástico. Liga con pullas.", "Tuit demoledor", "#f0c030", "#454260", "#6a668a", "#24222f", "#f0cc3a", "#2b2530", "#d8a62c");
            Add("netanyahu", "Benjamin Netanyahu", "Netanyahu", false, "León", "«He calculado esta cita con once movimientos de antelación.»", "Serio y calculador. Trae una cartulina con el plan.", "Presentación con cartulina", "#5f8fe0", "#dcb97a", "#f7e6c4", "#9a7840", "#6f8fae", "#2f4f94", "#2f4f94");
            Add("rajoy", "Mariano Rajoy", "Rajoy", false, "Perro pastor", "«Un beso es un beso, salvo que sea otra cosa.»", "Despistado. Sus frases no llevan a ninguna parte.", "Marcha rápida", "#58b8d8", "#8e949e", "#f6f3ec", "#5c626c", "#7a5a3a", "#2d5f9e", "#2d5f9e");
            Add("montero", "Irene Montero", "Montero", true, "Loba", "«Si alguien te molesta, me lo dices y muevo la mesa.»", "Musculosa, directa y protectora.", "Abrazo de loba", "#b04fc0", "#86614e", "#efd8c4", "#4b332b", "#7a4a2a", "#7d44a8", "#5c6349");
            Add("ayuso", "Isabel Díaz Ayuso", "Ayuso", true, "Tigresa", "«¿Cañas? No era una pregunta.»", "Fuerte y desafiante. Liga invitando a cañas.", "Ronda de la casa", "#ff6a3d", "#f3a24c", "#fff4e4", "#4a2a20", "#4a9a5a", "#2c2833", "#4d6fa8");
        }
        public static Personaje Get(string id) { foreach (Personaje p in Todos) if (p.id == id) return p; return null; }
    }

    public static class Art
    {
        const string K = D.Ink;
        public const double W = 460, H = 790;
        static string S(string f, params object[] a) { return string.Format(CultureInfo.InvariantCulture, f, a); }
        static void F(string path, string fill, double w = 4) { D.Path(path, fill, K, w); }
        static void FS(string path, string fill, double w = 4) { D.Sym(path, fill, K, w); }
        static void L(string path, string c, double w) { D.Path(path, null, c, w); }

        // ------------------------------------------------------------ Cuerpo común
        const string TorsoF = "M-56,238 C-74,244 -72,264 -63,292 C-56,316 -46,330 -44,352 C-46,376 -60,388 -62,416 L62,416 C60,388 46,376 44,352 C46,330 56,316 63,292 C72,264 74,244 56,238 C36,228 -36,228 -56,238 Z";
        const string TorsoT = "M-78,240 C-102,248 -100,272 -88,302 C-76,326 -64,338 -62,358 C-60,382 -62,394 -64,416 L64,416 C62,394 60,382 62,358 C64,338 76,326 88,302 C100,272 102,248 78,240 C46,228 -46,228 -78,240 Z";
        const string Leg = "M-60,404 C-68,470 -54,536 -48,570 C-54,620 -48,680 -45,722 L-15,722 C-13,680 -9,620 -13,570 C-7,520 -1,464 1,412 Z";
        const string LegT = "M-66,404 C-78,476 -62,536 -56,572 C-62,622 -54,680 -51,722 L-13,722 C-11,680 -7,620 -11,570 C-5,520 0,464 2,412 Z";
        static void Legs(string fur, double sockY, string sock, string stripe, bool strong = false)
        {
            string g = strong ? LegT : Leg;
            for (int s = -1; s <= 1; s += 2)
            {
                D.Push(0, 0, -s, 1); D.Path(g, fur); D.Clip(g);
                if (sock != null) { D.Rect(-90, sockY, 100, 340, 0, sock); if (stripe != null) { D.Rect(-90, sockY + 8, 100, 9, 0, stripe); D.Rect(-90, sockY + 24, 100, 9, 0, stripe); } }
                D.Path("M-20,400 C-24,500 -22,640 -20,730 L10,730 L10,400 Z", "#22120820"); D.Pop();
                D.Path(g, null, K, 4); if (sock != null && sockY > 420) L(S("M-{0},{1} Q-32,{2} -{3},{1}", sockY > 560 ? 50 : 55, sockY, sockY + 7, sockY > 560 ? 12 : 8), K, 3.5);
                D.Pop();
            }
        }
        static void Shoes(string c, string sole, bool boots, bool strong = false)
        {
            if (boots) FS(strong ? "M-60,632 L-6,632 C-8,680 -6,710 -8,728 L-8,752 L-70,752 C-78,732 -58,722 -54,712 C-56,690 -60,660 -60,632 Z" : "M-54,640 L-8,640 C-10,680 -9,710 -10,728 L-10,752 L-64,752 C-70,734 -52,724 -48,712 C-50,690 -54,664 -54,640 Z", c);
            else FS("M-48,710 L-13,710 C-10,724 -9,738 -11,750 L-62,750 C-68,734 -54,726 -48,710 Z", c);
            D.Sym(boots && strong ? "M-72,748 L-8,748 L-8,757 L-72,757 Z" : "M-64,747 L-11,747 L-11,756 L-64,756 Z", sole, K, 3);
        }
        static void Torso(string fill, bool strong) { string g = strong ? TorsoT : TorsoF; D.Path(g, fill); D.Clip(g); D.Path("M20,220 C44,280 24,340 40,420 L110,420 L110,220 Z", "#2a120820"); D.Pop(); D.Path(g, null, K, 4); }
        static void Skirt(string fill, string dark, bool plaid, string l1, string l2)
        {
            const string g = "M-46,354 L46,354 L88,498 Q66,511 44,502 Q22,513 0,504 Q-22,513 -44,502 Q-66,511 -88,498 Z";
            D.Path(g, fill); D.Clip(g);
            if (plaid)
            {
                foreach (double y in new[] { 384.0, 424, 464 }) { D.Line(-100, y, 100, y, l1, 10); D.Line(-100, y + 13, 100, y + 13, l2, 3); }
                foreach (double x in new[] { -0.75, -0.25, 0.25, 0.75 }) { D.Line(46 * x, 354, 88 * x, 510, l1, 9); D.Line(46 * x + 9, 354, 88 * x + 12, 510, l2, 3); }
            }
            foreach (double x in new[] { -0.52, 0.0, 0.52 }) D.Path(S("M{0},354 L{1},512 L{2},512 Z", 46 * x, 88 * x, 88 * x + 20), D.A(dark, 0.45));
            D.Pop(); D.Path(g, null, K, 4);
            foreach (double x in new[] { -0.52, 0.0, 0.52 }) D.Line(46 * x + 1, 372, 88 * x, 502, D.A(K, 0.7), 3);
        }
        static void Paw(double x, double y, string fur, bool strong)
        {
            double r = strong ? 18 : 14.5; D.Oval(x, y, r, r, fur, K, 4); D.Line(x - r * 0.28, y + r * 0.35, x - r * 0.28, y + r * 0.85, K, 2.5); D.Line(x + r * 0.35, y + r * 0.3, x + r * 0.35, y + r * 0.8, K, 2.5);
        }
        // Brazo: lado -1/1, pose, pelo, manga, 0 sin manga / 1 hasta el codo / 2 larga
        static double hx, hy;
        static void Arm(int side, string pose, string fur, string sleeve, int len, bool strong, double sw = 0)
        {
            double sx = strong ? 84 : 58, sy = 258, ex, ey, x, y;
            switch (pose)
            {
                case "cadera": ex = sx + 48; ey = 326; x = sx - 4; y = 374; break;
                case "pecho": ex = sx + 26; ey = 334; x = 30; y = 306; break;
                case "arriba": ex = sx + 46; ey = 332; x = sx + 50; y = 262; break;
                case "cruz": ex = sx + 12; ey = 336; x = -24; y = 322; break;
                case "mejilla": ex = sx + 34; ey = 316; x = 66; y = 236; break;
                default: ex = sx + 20; ey = 326; x = sx + 14; y = 396; break;
            }
            double w = strong ? 31 : 22; if (sw <= 0) sw = strong ? 40 : 30;
            D.Push(0, 0, side, 1);
            D.Limb(S("M{0},{1} L{2},{3} L{4},{5}", sx, sy, ex, ey, x, y), w, fur);
            if (len > 0)
            {
                double mx = ex + (x - ex) * 0.62, my = ey + (y - ey) * 0.62;
                D.Limb(len == 2 ? S("M{0},{1} L{2},{3} L{4},{5}", sx, sy, ex, ey, mx, my) : S("M{0},{1} L{2},{3}", sx, sy, sx + (ex - sx) * 0.8, sy + (ey - sy) * 0.8), sw, sleeve);
            }
            else if (strong) { L(S("M{0},{1} Q{2},{3} {4},{5}", sx + 4, sy + 16, sx + 18, sy + 34, sx + 6, sy + 52), D.A(K, 0.55), 3); }
            Paw(x, y, fur, strong); D.Pop(); hx = x * side; hy = y;
        }
        static void Bow(double x, double y, double s, string c, string dark)
        {
            D.Push(x, y, s, s);
            FS("M4,0 C14,-22 40,-24 42,-6 C44,8 40,20 34,18 C22,16 10,10 4,0 Z", c, 4 / s); F("M-6,6 L-20,38 L-8,34 L0,12 L8,34 L20,38 L6,6 Z", dark, 4 / s); F("M-9,-9 L9,-9 L9,10 L-9,10 Z", c, 4 / s); D.Pop();
        }

        // ------------------------------------------------------------ Cara
        const string HTuft = "M0,-70 C40,-70 73,-44 75,-4 L92,12 L75,18 L84,36 L64,36 C47,60 23,70 0,70 C-23,70 -47,60 -64,36 L-84,36 L-75,18 L-92,12 L-75,-4 C-73,-44 -40,-70 0,-70 Z";
        const string HRound = "M0,-68 C47,-68 79,-38 79,4 C79,46 45,70 0,70 C-45,70 -79,46 -79,4 C-79,-38 -47,-68 0,-68 Z";
        const string HBull = "M0,-66 C43,-66 72,-42 72,-6 C72,18 64,32 58,46 C45,67 23,74 0,74 C-23,74 -45,67 -58,46 C-64,32 -72,18 -72,-6 C-72,-42 -43,-66 0,-66 Z";
        const string Mask = "M-78,12 C-54,-4 -32,14 -21,-2 C-12,-24 12,-24 21,-2 C32,14 54,-4 78,12 L90,40 L64,38 C46,66 22,74 0,74 C-22,74 -46,66 -64,38 L-90,40 Z";
        const string EyeP = "M-16,6 C-18,-12 -8,-22 4,-22 C16,-21 20,-8 18,6 C15,18 -12,20 -16,6 Z";
        static void HeadBase(string g, string fur, Action inside)
        {
            D.Path(g, fur); D.Clip(g); if (inside != null) inside(); D.Path("M-100,26 C-56,62 40,66 100,-10 L100,90 L-100,90 Z", "#1c200a30"); D.Pop(); D.Path(g, null, K, 4.5);
        }
        static void Ears(string g, string gi, string fur, string inner, string tip = null, string gt = null)
        {
            FS(g, fur, 4.5); D.Sym(gi, inner); if (tip != null) { FS(gt, tip, 3); }
        }
        static void Eyes(Personaje p, char ex, int fr, double sep = 31, double y = 0, bool slit = false, string lid = null)
        {
            if (lid == null) lid = p.fur; bool fem = !p.ella;
            for (int s = -1; s <= 1; s += 2)
            {
                D.Push(s * sep, y, s, 1);
                bool wink = ex == 'c' && s == 1;
                if (wink) { L("M-17,5 Q0,-13 17,5", K, 5.5); L("M14,1 L25,-3 M10,-4 L19,-11", K, 4); }
                else if (fr == 1) { L("M-17,3 Q0,15 18,1", K, 5.5); L("M15,5 L25,8 M9,9 L16,16", K, 3.6); }
                else
                {
                    double gx = ex == 's' ? 5 * -s : ex == 'c' ? 2 * s : 0, gy = ex == 't' ? 3 : ex == 's' ? 3 : 0;
                    D.Path(EyeP, "#ffffff"); D.Clip(EyeP);
                    D.Oval(1 + gx, -1 + gy, 12.5, 16, D.Mix(p.iris, "#1a1026", 0.45)); D.Oval(1 + gx, 3 + gy, 10.5, 11, p.iris); D.Oval(1 + gx, 9 + gy, 7, 5, D.Mix(p.iris, "#ffffff", 0.45));
                    if (slit) D.Oval(1 + gx, -1 + gy, 3.4, 11, "#150d1c"); else D.Oval(1 + gx, -2 + gy, 6, 8.5, "#150d1c");
                    D.Oval(-3 * s + gx + 1, -9 + gy, 4.8, 5.4, "#ffffff"); D.Oval(5 * s + gx + 1, 6 + gy, 2.4, 2.6, "#ffffff"); D.Path("M-24,-30 L26,-30 L26,-15 Q0,-22 -24,-9 Z", "#3a180a24");
                    if (ex == 'e') D.Path("M-26,-32 L28,-32 L28,-17 L-26,2 Z", lid); else if (ex == 'c') D.Path("M-26,-32 L28,-32 L28,-7 L-26,-5 Z", lid); else if (ex == 't') D.Path("M-26,-32 L28,-32 L28,-5 L-26,-17 Z", lid); else if (p.ella || p.id == "netanyahu" || p.id == "rufian") D.Path("M-26,-32 L28,-32 L28,-13 L-26,-10 Z", lid);
                    D.Pop();
                    string top = ex == 'e' ? "M-17,-1 L19,-14 L20,-4" : ex == 'c' ? "M-18,-5 L20,-8" : ex == 't' ? "M-15,-13 L20,-6" : (p.ella || p.id == "netanyahu" || p.id == "rufian") ? "M-17,-8 Q2,-15 20,-9" : "M-17,4 C-18,-13 -8,-23 4,-23 C16,-22 21,-9 19,3";
                    L(top, K, 5.5); L("M-11,14 Q2,20 14,13", K, 2.4);
                    if (fem) L(ex == 't' ? "M18,-6 L29,-8 M18,0 L28,2" : "M17,-9 L28,-17 M19,-3 L30,-7", K, 3.8); else L("M18,-8 L27,-14", K, 4.2);
                }
                string b = ex == 'e' ? "M-17,-19 L18,-37" : ex == 't' || ex == 's' ? "M-15,-39 Q4,-38 19,-27" : ex == 'c' ? (s == -1 ? "M-14,-37 Q4,-49 21,-38" : "M-14,-24 Q4,-32 20,-26") : "M-14,-31 Q4,-41 21,-32";
                L(b, D.Mix(p.osc, K, 0.35), p.ella || p.id == "abascal" ? 8.5 : 5.5); D.Pop();
            }
        }
        static void Snout(char ex, int fr, string nose, double y = 0, bool wide = false)
        {
            D.Push(0, y);
            if (wide) { D.Oval(-13, 22, 5.5, 4, nose); D.Oval(13, 22, 5.5, 4, nose); }
            else { D.Path("M-12,13 Q0,7 12,13 Q13,22 0,28 Q-13,22 -12,13 Z", nose, K, 2.5); D.Oval(-4, 14, 4, 2, "#88ffffff"); L("M0,28 L0,36", K, 3); }
            if (fr == 2)
            {
                string m = ex == 'e' ? "M-17,52 Q0,34 17,52 Q10,62 0,60 Q-10,62 -17,52 Z" : ex == 't' ? "M-10,48 Q0,38 10,48 Q8,58 0,58 Q-8,58 -10,48 Z" : ex == 's' ? "M-8,42 Q0,38 8,42 Q9,53 0,53 Q-9,53 -8,42 Z" : "M-16,37 Q0,42 16,37 Q15,59 0,59 Q-15,59 -16,37 Z";
                D.Path(m, "#7a1f3a"); D.Clip(m); D.Oval(0, 59, 10, 7, "#f4899b"); if (ex == 'n' || ex == 'c') D.Path("M9,36 L15,36 L12,45 Z", "#ffffff"); D.Pop(); D.Path(m, null, K, 3.5);
            }
            else if (ex == 'e') { L("M-17,50 Q0,36 17,50", K, 4); D.Path("M-13,46 L-6,42 L-9,53 Z", "#ffffff", K, 2); }
            else if (ex == 't') L("M-12,49 Q0,38 12,49", K, 4);
            else if (ex == 's') L("M-13,44 q4.3,-6 8.6,0 t8.6,0 t8.6,0", K, 3.6);
            else if (ex == 'c') { L("M-15,38 Q-6,47 1,40 Q12,52 23,33", K, 4); D.Path("M10,43 L17,41 L15,51 Z", "#ffffff", K, 2); }
            else L("M-18,35 Q-9,47 0,36 Q9,47 18,35", K, 4);
            D.Pop();
        }
        static void Fx(char ex, bool dark = false)
        {
            string b = dark ? "#ff5f8a" : "#ff5a7d"; double a = ex == 's' ? 0.75 : ex == 'c' ? 0.5 : 0.25;
            if (ex != 'e' && ex != 't') { D.Oval(-54, 22, ex == 's' ? 18 : 14, ex == 's' ? 10 : 7, D.A(b, a)); D.Oval(54, 22, ex == 's' ? 18 : 14, ex == 's' ? 10 : 7, D.A(b, a)); }
            if (ex == 's') { D.Oval(0, 6, 22, 5, D.A(b, 0.4)); foreach (int s in new[] { -1, 1 }) for (int i = -1; i <= 1; i++) D.Line(s * 54 + i * 9 + 3, 16, s * 54 + i * 9 - 3, 28, "#d63a63", 2.8); }
        }
        static void FxTop(char ex)
        {
            if (ex == 's') { F("M80,-62 C94,-44 92,-32 80,-32 C68,-32 66,-44 80,-62 Z", "#8fd8ff", 3); }
            if (ex == 'e') { D.Push(78, -66); L("M-14,-5 Q-4,-4 -5,-14 M5,-14 Q4,-4 14,-5 M14,5 Q4,4 5,14 M-5,14 Q-4,4 -14,5", "#e8304a", 5.5); D.Pop(); }
            if (ex == 't') { F("M-52,16 C-42,32 -44,44 -53,44 C-62,44 -62,32 -52,16 Z", "#8fd8ff", 3); D.Oval(-56, 35, 2.6, 4, "#ffffff"); }
            if (ex == 'c') { D.Heart(98, -58, 1.9, "#ff5f8f", K, 3.5, 14); D.Heart(118, -92, 1.15, "#ff9ab8", K, 3, -10); }
        }

        // Dibuja la cabeza centrada en el origen
        public static void Head(Personaje p, char ex, int fr) { Head0(p, ex, fr); FxTop(ex); }
        static void Head0(Personaje p, char ex, int fr)
        {
            switch (p.id)
            {
                case "sanchez":
                    Ears("M24,-56 L66,-124 C82,-96 82,-60 68,-32 Z", "M42,-58 L64,-102 C71,-82 71,-62 64,-46 Z", p.fur, "#e9a9b5"); HeadBase(HTuft, p.fur, delegate { D.Path(Mask, p.luz); });
                    Eyes(p, ex, fr); Snout(ex, fr, "#2c2233"); Fx(ex);
                    F("M-60,-36 C-70,-84 -28,-108 12,-104 C52,-104 72,-74 62,-36 C52,-54 40,-62 22,-64 C28,-58 28,-52 24,-46 C6,-66 -36,-62 -60,-36 Z", "#3c4258"); L("M-40,-66 C-20,-86 10,-90 34,-80 M-28,-60 C-10,-74 6,-78 20,-74", "#6a728e", 4); break;
                case "feijoo":
                    FS("M32,-62 C34,-94 84,-98 86,-58 C88,-38 74,-28 62,-26 Z", p.fur, 4.5); D.Sym("M46,-58 C48,-78 74,-78 74,-56 C74,-46 68,-40 62,-38 Z", "#e2a58e"); HeadBase(HRound, p.fur, delegate { D.Oval(0, 40, 38, 29, p.luz); });
                    Eyes(p, ex, fr, 32, -4); Snout(ex, fr, "#3a2320", 3); Fx(ex);
                    D.Rect(-60, -30, 53, 48, 18, "#22cfefff", K, 6); D.Rect(7, -30, 53, 48, 18, "#22cfefff", K, 6); L("M-7,-8 Q0,-14 7,-8 M-60,-10 L-74,-14 M60,-10 L74,-14", K, 5); D.Line(-50, -18, -42, -26, "#ccffffff", 4); D.Line(17, -18, 25, -26, "#ccffffff", 4);
                    F("M-62,-34 C-60,-76 -18,-92 16,-86 C50,-84 66,-60 62,-34 C46,-54 20,-58 -8,-56 C-28,-58 -46,-52 -62,-34 Z", "#5a4a48"); L("M-36,-62 C-16,-76 14,-78 38,-66", "#86716d", 4); break;
                case "abascal":
                    FS("M40,-58 C66,-58 92,-80 86,-116 C112,-88 108,-44 64,-34 Z", "#f3e4c6", 4.5); D.Sym("M88,-100 C98,-84 94,-70 84,-60 C90,-74 90,-86 88,-100 Z", "#b89a72"); FS("M66,-26 C92,-44 118,-34 124,-12 C108,2 84,0 66,-8 Z", p.fur, 4.5); D.Sym("M78,-20 C94,-30 108,-24 114,-12 C100,-6 88,-8 78,-12 Z", "#e2a58e");
                    HeadBase(HBull, p.fur, delegate { D.Path("M-80,8 C-66,30 -44,20 -34,30 L34,30 C44,20 66,30 80,8 L80,90 L-80,90 Z", p.osc); });
                    F("M-60,34 C-46,72 -26,96 0,98 C26,96 46,72 60,34 C46,54 30,60 0,60 C-30,60 -46,54 -60,34 Z", p.osc); D.Oval(0, 33, 37, 24, p.luz, K, 4); Eyes(p, ex, fr, 32, -8); Snout(ex, fr, "#6a3a34", 0, true); Fx(ex);
                    L("M-7,26 C-9,40 9,40 7,26", "#e8b93a", 5); F("M-48,-46 C-46,-82 -22,-92 -2,-84 C14,-98 46,-86 50,-46 C38,-60 28,-62 18,-56 C10,-66 -4,-64 -10,-54 C-22,-62 -36,-60 -48,-46 Z", "#2c1c19"); break;
                case "alvise":
                    Ears("M22,-54 L74,-138 C92,-102 92,-62 72,-28 Z", "M42,-56 L70,-108 C80,-84 78,-62 68,-42 Z", p.fur, "#ffe6d0", p.osc, "M54,-106 L74,-138 C82,-122 87,-106 88,-92 C78,-102 66,-106 54,-106 Z"); HeadBase(HTuft, p.fur, delegate { D.Path("M-96,8 C-60,2 -42,34 -20,6 C-10,-6 10,-6 20,6 C42,34 60,2 96,8 L96,90 L-96,90 Z", p.luz); });
                    Eyes(p, ex, fr); Snout(ex, fr, "#3a2020"); Fx(ex);
                    F("M-66,-22 C-78,-80 -36,-110 6,-104 C52,-108 80,-72 64,-20 C60,-40 50,-50 38,-54 C34,-40 26,-34 16,-30 C18,-42 14,-50 8,-54 C-4,-36 -20,-26 -34,-24 C-28,-34 -28,-42 -30,-48 C-46,-44 -58,-36 -66,-22 Z", "#6b4028"); L("M-44,-62 C-26,-84 4,-88 26,-78 M4,-70 C18,-74 36,-70 46,-60", "#9a6240", 4); break;
                case "iglesias":
                    Ears("M22,-58 L62,-116 C80,-94 82,-58 70,-32 Z", "M40,-60 L60,-98 C70,-80 70,-62 64,-46 Z", p.fur, "#e9a9a0"); HeadBase(HRound, p.fur, delegate { D.Path("M-28,14 C-24,-4 24,-4 28,14 C54,30 40,74 0,76 C-40,74 -54,30 -28,14 Z", p.luz); D.Sym("M82,-8 L52,-2 L82,6 Z M84,14 L56,16 L80,26 Z", p.osc); });
                    Eyes(p, ex, fr, 32, -2, true); D.Path("M-12,60 C-8,66 8,66 12,60 C14,76 6,88 0,90 C-6,88 -14,76 -12,60 Z", "#4a3024", K, 3); Snout(ex, fr, "#c0606a"); Fx(ex); D.Sym("M44,36 L88,28 M44,44 L88,48", null, "#5a4a44", 2.6);
                    F("M-68,-28 C-72,-78 -36,-94 0,-94 C36,-94 72,-78 68,-28 C58,-52 40,-66 22,-70 L4,-58 L-14,-70 C-38,-66 -58,-52 -68,-28 Z", "#4e3326"); L("M-46,-56 C-34,-74 -20,-80 -10,-82 M46,-56 C34,-74 20,-80 10,-82", "#7a5440", 3.5); D.Oval(78, -52, 7, 7, null, "#e8b93a", 4); D.Oval(-78, -52, 7, 7, null, "#e8b93a", 4); D.Oval(80, -70, 3.5, 3.5, "#e8b93a", K, 2); break;
                case "vito":
                    FS("M34,-54 C36,-84 74,-88 78,-56 C80,-40 70,-32 60,-30 Z", p.osc, 4.5); D.Sym("M46,-54 C48,-70 68,-70 68,-54 C68,-46 64,-42 60,-40 Z", "#e2a58e"); HeadBase(HRound, p.fur, delegate { D.Path("M-84,-14 C-56,-40 -18,-32 0,-14 C18,-32 56,-40 84,-14 C84,14 60,28 38,25 C18,22 10,4 0,4 C-10,4 -18,22 -38,25 C-60,28 -84,14 -84,-14 Z", p.osc); D.Oval(0, 40, 32, 28, p.luz); });
                    Eyes(p, ex, fr, 32, -4, false, p.osc); Snout(ex, fr, "#5a3040"); Fx(ex, true); D.Sym("M40,38 L82,32 M40,45 L82,50", null, "#8a7462", 2.4);
                    F("M-60,-30 C-78,-54 -58,-78 -42,-76 C-42,-98 -8,-104 2,-90 C16,-106 48,-94 46,-74 C66,-74 76,-50 60,-30 C54,-44 44,-46 36,-42 C32,-54 18,-56 12,-46 C4,-58 -12,-56 -16,-46 C-26,-54 -36,-50 -38,-42 C-48,-46 -56,-42 -60,-30 Z", "#4a2f25"); L("M-46,-60 q8,-12 18,-6 M-6,-74 q8,-10 18,-3 M34,-64 q10,-6 16,4", "#7d5442", 4); break;
                case "rufian":
                    FS("M24,-60 C28,-100 70,-104 80,-72 C84,-52 74,-36 64,-28 Z", p.fur, 4.5); D.Sym("M40,-60 C44,-82 64,-84 68,-66 C70,-54 66,-46 60,-40 Z", "#a07a9c"); HeadBase(HRound, p.fur, delegate { D.Path("M-28,16 C-24,2 24,2 28,16 C50,32 38,72 0,74 C-38,72 -50,32 -28,16 Z", p.luz); D.Path("M-90,18 C-64,34 -50,40 -40,52 C-20,64 20,64 40,52 C50,40 64,34 90,18 L90,90 L-90,90 Z", "#8824222f"); });
                    Eyes(p, ex, fr, 32, -2, true); Snout(ex, fr, "#1a1622"); Fx(ex, true); D.Sym("M44,34 L88,28 M44,42 L88,46", null, "#a8a4c4", 2.4);
                    F("M-62,-34 C-66,-78 -30,-100 8,-98 C50,-98 70,-66 62,-34 C56,-48 50,-54 42,-56 L36,-46 L22,-60 L8,-46 L-8,-60 L-24,-46 L-36,-58 C-48,-54 -56,-46 -62,-34 Z", "#191621"); L("M-38,-68 C-18,-86 16,-88 38,-74", "#5b5676", 4); D.Oval(-72, -44, 5, 5, "#f0cc3a", K, 2.5); break;
                case "netanyahu":
                    F("M0,-116 L22,-104 L44,-112 L58,-94 L82,-94 L86,-70 L108,-60 L104,-36 L122,-18 L110,2 L122,24 L104,38 L106,62 L84,66 L76,90 L54,84 L40,104 L20,92 L0,106 L-20,92 L-40,104 L-54,84 L-76,90 L-84,66 L-106,62 L-104,38 L-122,24 L-110,2 L-122,-18 L-104,-36 L-108,-60 L-86,-70 L-82,-94 L-58,-94 L-44,-112 L-22,-104 Z", "#c3c9d6", 4.5); D.Sym("M20,-92 L36,-100 M58,-80 L72,-84 M82,-54 L94,-52 M92,-14 L106,-16 M90,24 L106,24 M78,54 L90,56 M54,72 L62,80", null, "#8e95a6", 5);
                    FS("M34,-62 C38,-90 72,-90 74,-64 C74,-48 66,-40 58,-36 Z", p.fur, 4.5); D.Sym("M46,-60 C48,-76 64,-76 64,-62 C64,-54 60,-48 56,-46 Z", "#e2a58e"); HeadBase(HRound, p.fur, delegate { D.Path("M-26,16 C-22,2 22,2 26,16 C52,30 42,76 0,76 C-42,76 -52,30 -26,16 Z", p.luz); });
                    Eyes(p, ex, fr, 32, -2); Snout(ex, fr, "#7a4638"); Fx(ex); L("M-46,28 Q-42,34 -44,42 M46,28 Q42,34 44,42", D.A(K, 0.5), 3);
                    F("M-58,-36 C-70,-78 -30,-104 14,-98 C52,-98 68,-66 58,-38 C46,-56 24,-60 2,-62 C-18,-64 -42,-58 -58,-36 Z", "#dfe3eb"); L("M-40,-62 C-20,-82 14,-84 40,-70 M-26,-60 C-8,-72 12,-74 28,-68", "#a4abba", 4); break;
                case "rajoy":
                    HeadBase(HRound, p.fur, delegate { D.Path("M-16,-80 C-24,-30 -30,0 -44,30 L44,30 C30,0 24,-30 16,-80 Z", p.luz); }); FS("M50,-58 C92,-74 112,-26 102,20 C96,38 80,34 72,14 C66,-6 58,-30 50,-58 Z", p.osc, 4.5);
                    F("M-66,16 C-78,34 -62,48 -66,60 C-48,66 -50,84 -36,88 C-26,86 -16,104 0,102 C16,104 26,86 36,88 C50,84 48,66 66,60 C62,48 78,34 66,16 C50,34 34,24 0,24 C-34,24 -50,34 -66,16 Z", p.luz); L("M-40,58 q4,12 12,16 M40,58 q-4,12 -12,16 M0,76 l0,14", "#c9c4b8", 4);
                    Eyes(p, ex, fr, 32, -6); Snout(ex, fr, "#2c2a33"); Fx(ex);
                    F("M-64,-30 C-74,-76 -34,-100 0,-94 C34,-100 74,-76 64,-30 C54,-40 46,-42 40,-34 C34,-50 22,-52 14,-40 C8,-52 -8,-52 -14,-40 C-22,-52 -34,-50 -40,-34 C-46,-42 -54,-40 -64,-30 Z", "#d9dbe0"); L("M-36,-62 C-20,-78 4,-80 26,-72", "#a6abb5", 4); D.Rect(-68, -76, 136, 15, 6, "#e0455a", K, 4); Bow(48, -86, 0.72, "#ff8fb0", "#e0607f"); break;
                case "montero":
                    Ears("M24,-56 L64,-118 C82,-94 82,-60 68,-32 Z", "M42,-58 L62,-98 C71,-80 71,-62 64,-46 Z", p.fur, "#e2a590"); HeadBase(HTuft, p.fur, delegate { D.Path(Mask, p.luz); });
                    Eyes(p, ex, fr); Snout(ex, fr, "#33211f"); Fx(ex);
                    F("M-70,20 C-84,-20 -84,-86 -26,-104 C22,-118 78,-92 76,-30 C66,-56 50,-66 32,-68 C10,-50 -30,-44 -52,-26 C-62,-12 -64,4 -70,20 Z", "#3b2620"); L("M-60,-32 C-54,-70 -20,-90 16,-88 M-40,-48 C-24,-70 6,-78 28,-76", "#6b493c", 4.5); D.Push(52, 40, 1, 1, -18); D.Rect(-15, -6, 30, 12, 5, "#f7d9b8", K, 3); D.Rect(-5, -6, 10, 12, 0, "#e8b98a"); D.Pop(); D.Oval(-76, -46, 5.5, 5.5, "#d77bea", K, 2.5); break;
                case "ayuso":
                    FS("M28,-60 C32,-98 78,-98 82,-62 C84,-44 72,-32 62,-28 Z", p.fur, 4.5); D.Sym("M42,-58 C46,-80 68,-80 70,-60 C70,-50 66,-42 60,-38 Z", "#fff0dc"); HeadBase(HTuft, p.fur, delegate { D.Path("M-34,10 C-20,-4 20,-4 34,10 C70,16 60,76 0,78 C-60,76 -70,16 -34,10 Z", p.luz); D.Sym("M88,-10 L56,-4 L86,4 Z M96,14 L58,14 L90,24 Z M80,34 L52,30 L70,44 Z", p.osc); });
                    Eyes(p, ex, fr); Snout(ex, fr, "#c4626a"); Fx(ex); D.Sym("M40,36 L78,34 M40,43 L76,50", null, "#7a5a4c", 2.4);
                    F("M-74,34 C-92,-10 -88,-92 -22,-106 C34,-116 90,-84 84,-20 C84,4 80,20 74,34 C68,16 72,-16 58,-40 C40,-42 24,-52 14,-64 C0,-44 -36,-36 -56,-34 C-68,-12 -70,12 -74,34 Z", "#2e1f22"); L("M-62,-40 C-54,-76 -22,-92 12,-88 M30,-78 C54,-70 66,-50 70,-26", "#614348", 4.5); break;
            }
        }

        // ------------------------------------------------------------ Figura completa (460 x 790)
        public static void Figure(Personaje p, char ex, int fr)
        {
            D.Push(W / 2, 10); bool st = p.ella; string f = p.fur; double tilt = ex == 'c' ? 6 : ex == 's' ? -5 : ex == 't' ? 4 : 0;
            switch (p.id)
            {
                case "sanchez":
                    F("M20,420 C100,452 160,400 160,322 C160,270 196,262 200,316 C206,430 120,510 30,470 Z", f); D.Path("M166,300 C172,272 196,272 198,316 C200,340 194,362 184,380 C186,346 178,318 166,300 Z", p.luz);
                    Legs(f, 540, "#2b2f45", null); Shoes("#23222e", "#e0455a", false); Skirt(p.ropa, "#1c2444", false, null, null); D.Line(-52, 378, 52, 378, "#e0455a", 4);
                    Torso(p.ropa, false); F("M-22,232 L22,232 L10,330 L0,342 L-10,330 Z", "#fdfdfd"); F("M-7,244 L7,244 L10,316 L0,332 L-10,316 Z", "#e0455a"); F("M-10,234 L10,234 L6,250 L-6,250 Z", "#e0455a"); FS("M14,228 L44,240 L34,268 L40,276 L4,346 L10,300 Z", "#42518a"); D.Oval(0, 366, 4.5, 4.5, "#e8b93a", K, 2.5); D.Path("M34,290 L54,284 L56,298 L36,302 Z", "#ffffff", K, 2.5);
                    Arm(-1, "cadera", f, p.ropa, 2, false); Arm(1, ex == 'c' || ex == 's' ? "mejilla" : "abajo", f, p.ropa, 2, false); break;
                case "feijoo":
                    D.Oval(70, 424, 24, 22, f, K, 4); Legs(f, 580, "#f1ead9", "#2f5c8a"); Shoes("#6b3f2a", "#3a2320", false); Skirt("#2f5c8a", "#16304e", true, "#7fb0d8", "#f3d98a");
                    Torso(p.ropa, false); D.Clip(TorsoF); D.Rect(-90, 296, 180, 12, 0, "#f1ead9"); D.Rect(-90, 312, 180, 6, 0, "#5d7f6b"); for (int i = -5; i <= 5; i++) D.Path(S("M{0},330 l8,10 l8,-10 l-8,-10 Z", i * 20 - 8), "#f1ead9"); D.Rect(-90, 396, 180, 30, 0, "#6b8d78"); D.Pop(); D.Path(TorsoF, null, K, 4); FS("M0,240 L18,228 L36,240 L22,262 Z", "#ffffff"); D.Oval(0, 252, 3, 3, K);
                    if (ex == 's' || ex == 'n') { Arm(-1, "pecho", f, p.ropa, 2, false); Arm(1, "pecho", f, p.ropa, 2, false); } else { Arm(-1, "abajo", f, p.ropa, 2, false); Arm(1, ex == 'e' ? "cadera" : "mejilla", f, p.ropa, 2, false); } break;
                case "abascal":
                    D.Limb("M30,410 C110,440 140,480 128,560", 9, f); F("M116,550 C104,580 114,610 130,618 C146,604 150,576 140,550 Z", p.osc); Legs(f, 470, p.ropa2, null); Legs2("#d8c49a", 520); D.Rect(-52, 398, 104, 16, 3, "#6b3f2a", K, 4); Shoes("#6b3f2a", "#2c1c19", true);
                    Torso("#fbf7ef", false); D.Path("M-60,244 C-72,250 -70,266 -62,292 C-55,318 -45,332 -43,352 C-46,376 -58,386 -60,404 L0,420 L0,330 L-28,236 Z", p.ropa, K, 4); D.Path("M60,244 C72,250 70,266 62,292 C55,318 45,332 43,352 C46,376 58,386 60,404 L0,420 L0,330 L28,236 Z", D.Mix(p.ropa, K, 0.15), K, 4); foreach (int y in new[] { 348, 372, 396 }) D.Oval(8, y, 4, 4, "#e8b93a", K, 2.5); L("M-52,356 L-24,362", "#e8b93a", 3.5);
                    Arm(-1, ex == 's' || ex == 't' ? "pecho" : "cadera", f, "#fbf7ef", 2, false, 34); Arm(1, ex == 'c' ? "mejilla" : ex == 'e' ? "cadera" : "abajo", f, "#fbf7ef", 2, false, 34); Bow(0, 252, 1.05, "#e8455a", "#b52c44"); break;
                case "alvise":
                    F("M24,430 C120,470 190,400 176,300 C172,262 206,256 214,306 C230,430 130,540 30,480 Z", f); F("M176,300 C172,262 206,256 214,306 C218,340 212,370 200,394 C196,370 186,352 180,336 Z", p.luz);
                    Legs(f, 510, "#f4f1ff", "#b07be0"); Shoes("#ffffff", "#b07be0", false); F("M-62,236 C-92,248 -100,340 -92,456 C-60,472 60,472 92,456 C100,340 92,248 62,236 C40,226 -40,226 -62,236 Z", p.ropa); L("M-90,440 C-50,454 50,454 90,440", "#6a558f", 5); F("M-46,376 L46,376 L60,428 L-60,428 Z", "#5b4880"); D.Path("M20,230 C60,300 40,400 56,466 L98,456 C102,340 92,250 62,236 Z", "#2a120820"); D.Out("22:00", 0, 304, 25, "#e9d8ff", K, 2.5);
                    Arm(-1, ex == 's' || ex == 't' ? "pecho" : "abajo", f, p.ropa, 2, false, 42); Arm(1, "arriba", f, p.ropa, 2, false, 42); D.Push(hx, hy - 16, 1, 1, 10); D.Rect(-14, -30, 28, 50, 6, "#1d1a28", K, 4); D.Rect(-10, -25, 20, 38, 3, "#8fe8ff"); D.Heart(0, -6, 0.8, "#ff5f8f"); D.Pop(); Paw2(hx, hy, f); F("M-70,214 C-84,262 -40,276 0,276 C40,276 84,262 70,214 C52,246 -52,246 -70,214 Z", "#5b4880"); D.Line(-16, 268, -18, 306, "#e9d8ff", 4.5); D.Line(16, 268, 18, 306, "#e9d8ff", 4.5); break;
                case "iglesias":
                    D.Limb("M24,410 C120,450 150,380 142,320 C138,280 166,262 178,286", 17, f); L("M118,412 l12,12 M138,376 l16,4 M138,336 l16,-4", p.osc, 6); D.Limb("M50,82 C110,84 122,150 98,206 C92,224 98,240 106,248", 26, "#4e3326"); L("M66,92 C104,98 110,150 92,200", "#7a5440", 4); D.Oval(58, 84, 11, 11, "#9a5cc8", K, 4);
                    Legs(p.ropa2, 1000, null, null); D.Path("M-46,560 L-20,560 L-24,584 L-48,582 Z", p.fur, K, 3); L("M20,470 L40,474 M22,482 L40,486", "#9fb4d8", 3); Shoes("#7a4a34", "#2c1c19", false); D.Rect(-52, 396, 104, 18, 3, "#4a3024", K, 4); D.Rect(-11, 394, 22, 22, 3, "#e8b93a", K, 3.5);
                    Torso(p.ropa, false); L("M0,262 L0,398", "#b9b2a4", 3); FS("M0,250 L14,226 L36,238 L22,268 Z", p.ropa); F("M-9,254 L9,254 L15,330 L2,350 L-8,330 Z", "#9a5cc8"); foreach (int y in new[] { 362, 384 }) D.Oval(0, y, 3.2, 3.2, "#8a8274"); D.Oval(-34, 300, 8, 8, "#9a5cc8", K, 2.5);
                    Arm(-1, ex == 's' || ex == 't' ? "pecho" : "cadera", f, p.ropa, 1, false, 33); Arm(1, ex == 'e' ? "arriba" : ex == 'c' ? "mejilla" : "abajo", f, p.ropa, 1, false, 33); break;
                case "vito":
                    F("M22,424 C84,460 140,436 156,380 C166,348 188,356 184,390 C176,460 100,510 28,470 Z", f); F("M156,380 C166,348 188,356 184,390 C182,404 176,418 168,430 C164,412 160,394 156,380 Z", p.osc);
                    Legs(f, 522, "#ffffff", "#c8434a"); Legs2(p.ropa2, 480); Shoes("#ffffff", "#c8434a", false); Torso("#ffffff", false); F("M-58,240 C-76,246 -74,264 -65,292 C-58,316 -48,332 -47,352 C-50,376 -60,388 -62,410 L-22,414 L-16,300 L-26,234 Z", p.ropa); F("M58,240 C76,246 74,264 65,292 C58,316 48,332 47,352 C50,376 60,388 62,410 L22,414 L16,300 L26,234 Z", D.Mix(p.ropa, K, 0.12)); D.Out("?", -42, 268, 30, "#ffffff", K, 2.5); L("M-62,398 L-22,404 M62,398 L22,404", "#ffffff", 4.5);
                    Arm(-1, ex == 's' || ex == 't' ? "pecho" : "cadera", f, "#ffffff", 2, false); Arm(1, "arriba", f, "#ffffff", 2, false); D.Push(hx, hy, 1, 1, -16); D.Rect(-6, -26, 12, 50, 5, "#2c2838", K, 4); D.Rect(-18, -44, 36, 24, 5, "#f08a3c", K, 4); D.Out("¿?", 0, -44, 16, "#ffffff", K, 1.5); D.Oval(0, -56, 14, 15, "#56506a", K, 4); L("M-9,-60 L9,-60 M-10,-54 L10,-54 M-4,-68 L-4,-46 M4,-68 L4,-46", "#2c2838", 2.4); D.Pop(); Paw2(hx, hy, f); break;
                case "rufian":
                    D.Limb("M24,410 C130,450 170,370 150,300 C142,262 172,240 190,262", 16, f); Legs(f, 530, "#1c1926", null); Shoes("#1c1926", "#8a86a4", true); Skirt(p.ropa2, "#7a5510", true, "#f3d066", "#8a5a18"); L("M-46,376 C-40,420 -70,430 -66,392", "#d8dbe6", 4.5);
                    Torso("#f7f5f0", false); D.Out("YA.", 0, 290, 25, "#2b2530", "#f7f5f0", 1); F("M-58,238 C-78,244 -76,264 -67,292 C-60,316 -52,332 -50,372 L-24,378 L-20,300 L-34,234 Z", p.ropa); F("M58,238 C78,244 76,264 67,292 C60,316 52,332 50,372 L24,378 L20,300 L34,234 Z", p.ropa); FS("M20,230 L46,236 L42,274 L20,300 Z", "#463c50"); D.Sym("M22,304 L25,374", null, "#d8dbe6", 4); L("M-58,328 L-42,336", "#d8dbe6", 4);
                    Arm(-1, ex == 's' ? "mejilla" : "cadera", f, p.ropa, 2, false, 32); Arm(1, ex == 'e' || ex == 'n' ? "cadera" : ex == 't' ? "pecho" : "abajo", f, p.ropa, 2, false, 32); break;
                case "netanyahu":
                    D.Limb("M24,410 C110,450 160,420 158,340", 13, f); F("M144,344 C134,312 150,286 162,278 C178,296 182,320 172,346 Z", "#c3c9d6"); Legs(p.ropa2, 1000, null, null); L("M-32,440 L-31,700 M32,440 L31,700", "#1c3268", 3); Shoes("#1f2233", "#8e95a6", false);
                    Torso(p.ropa, false); F("M-24,232 L24,232 L8,336 L0,344 L-8,336 Z", "#ffffff"); F("M-8,262 L8,262 L12,326 L0,344 L-12,326 Z", "#7f9fe0"); L("M-9,286 L9,278 M-10,304 L10,296", "#ffffff", 3); FS("M16,228 L46,240 L36,268 L42,278 L2,350 L10,300 Z", "#3d62b2"); D.Oval(0, 366, 4.5, 4.5, "#e8b93a", K, 2.5); D.Oval(0, 390, 4.5, 4.5, "#e8b93a", K, 2.5); D.Path("M34,292 L54,286 L52,276 L44,282 L36,278 Z", "#ffffff", K, 2.5);
                    Arm(1, ex == 'e' || ex == 't' ? "abajo" : "pecho", f, p.ropa, 2, false); Arm(-1, ex == 's' ? "mejilla" : "cadera", f, p.ropa, 2, false); Bow(0, 256, 0.78, "#7f9fe0", "#5a7cc4"); break;
                case "rajoy":
                    F("M24,424 C70,440 110,404 122,356 C134,316 172,330 160,372 C146,440 90,490 28,466 Z", p.luz); Legs(f, 610, "#ffffff", "#e0455a"); Legs2(p.ropa2, 496); D.Sym("M-64,430 L-66,494", null, "#ffffff", 6); Shoes("#f6f3ec", "#e0455a", false);
                    Torso(p.ropa, false); D.Clip(TorsoF); D.Path("M-80,232 L80,232 L80,272 L0,300 L-80,272 Z", "#e0455a"); D.Path("M-80,272 L0,300 L80,272 L80,282 L0,310 L-80,282 Z", "#ffffff"); D.Pop(); D.Path(TorsoF, null, K, 4); L("M0,250 L0,410", "#ffffff", 4); FS("M0,250 L4,226 L36,234 L30,252 Z", p.ropa); D.Rect(14, 326, 34, 28, 3, "#ffffff", K, 3); D.Text("42", 31, 330, 16, K, 1, D.Title, true);
                    Arm(-1, ex == 'e' ? "cadera" : ex == 's' || ex == 't' ? "pecho" : "arriba", f, p.ropa, 2, false); Arm(1, ex == 'c' ? "mejilla" : ex == 'n' ? "abajo" : "cadera", f, p.ropa, 2, false); break;
                case "montero":
                    F("M24,420 C100,450 168,410 164,330 C162,278 200,268 206,322 C214,436 124,514 32,474 Z", f); D.Path("M170,308 C174,280 200,278 204,322 C206,346 200,368 190,386 C190,352 184,326 170,308 Z", p.luz); Legs(p.ropa2, 1000, null, null, true); FS("M-72,520 L-30,516 L-28,566 L-66,572 Z", "#6b7356", 3.5); Shoes("#3a2c2a", "#1a1416", true, true); D.Sym("M-52,660 L-18,654 M-52,676 L-18,670 M-52,692 L-18,686", null, "#d8c49a", 3.5);
                    Torso(f, true); D.Clip(TorsoT); D.Path("M-46,228 L-36,262 C-24,284 24,284 36,262 L46,228 L68,232 C70,290 84,310 100,320 L90,420 L-90,420 L-100,320 C-84,310 -70,290 -68,232 Z", p.ropa, K, 4); D.Path("M20,280 C44,320 24,370 40,420 L110,420 L110,280 Z", "#2a120820"); D.Pop(); D.Path(TorsoT, null, K, 4); L("M-40,316 Q-20,326 0,318 Q20,326 40,316", D.A(K, 0.45), 3); D.Heart(0, 352, 1.7, "#f3c6ff", K, 3); D.Rect(-66, 398, 132, 18, 3, "#3a2c2a", K, 4); D.Rect(-12, 395, 24, 24, 3, "#d8dbe6", K, 3.5);
                    Arm(-1, ex == 's' || ex == 't' ? "pecho" : "cadera", f, null, 0, true); if (ex != 's' && ex != 't') D.Limb("M-106,352 L-99,356", 30, "#d8c49a", 3); Arm(1, ex == 'e' || ex == 'c' ? "arriba" : ex == 's' ? "mejilla" : "abajo", f, null, 0, true); break;
                case "ayuso":
                    D.Limb("M30,410 C130,450 176,380 160,310 C152,268 178,246 196,266", 20, f); L("M112,414 l10,16 M144,384 l18,8 M150,340 l20,-2 M152,298 l18,-8", p.osc, 7); Legs(p.ropa2, 1000, null, null, true); L("M-58,452 L-38,456 M-60,464 L-40,468 M22,560 L48,564", "#a9c0e8", 3.5); Shoes("#2c2833", "#e8b93a", true, true);
                    Torso("#ffffff", true); D.Push(0, 312); F("M0,22 C-22,14 -24,-10 -10,-14 C-4,-16 4,-16 10,-14 C24,-10 22,14 0,22 Z", "#e8304a", 3); F("M-14,-14 L-4,-24 L0,-16 L4,-24 L14,-14 L0,-8 Z", "#4fae54", 2.5); foreach (int i in new[] { -8, 0, 8 }) D.Oval(i, i == 0 ? 8 : -1, 1.6, 2.2, "#ffe08a"); D.Pop(); F("M-80,240 C-106,248 -104,272 -92,302 C-80,326 -70,340 -68,384 L-32,392 L-26,300 L-46,232 Z", p.ropa); F("M80,240 C106,248 104,272 92,302 C80,326 70,340 68,384 L32,392 L26,300 L46,232 Z", p.ropa); FS("M26,228 L60,236 L56,276 L27,304 Z", "#474052"); D.Sym("M29,308 L33,386", null, "#e8d08a", 4); D.Rect(-64, 398, 128, 17, 3, "#5a3a2a", K, 4); D.Rect(-12, 395, 24, 23, 3, "#e8b93a", K, 3.5);
                    Arm(-1, ex == 's' || ex == 't' ? "pecho" : "cadera", f, p.ropa, 2, true); Arm(1, ex == 'e' ? "cadera" : "arriba", f, p.ropa, 2, true); if (ex != 'e') { D.Push(hx, hy - 14, 1, 1, 8); F("M-15,-34 L15,-34 L12,20 L-12,20 Z", "#f3b63a"); D.Rect(-15, -42, 30, 14, 6, "#fffbe8", K, 3.5); L("M-6,-18 L-5,8", "#ffe39a", 4); D.Pop(); Paw2(hx, hy + 4, f, true); } break;
            }
            D.Rect(-19, 206, 38, 34, 10, D.Mix(f, K, 0.12)); // cuello
            if (p.id == "feijoo") FS("M0,248 L14,226 L38,234 L24,262 Z", "#ffffff"); if (p.id == "alvise") F("M-60,222 C-60,262 -30,268 0,268 C30,268 60,262 60,222 C40,240 -40,240 -60,222 Z", "#5b4880"); if (p.id == "abascal") Bow(0, 256, 1.05, "#e8455a", "#b52c44"); if (p.id == "netanyahu") Bow(0, 258, 0.78, "#7f9fe0", "#5a7cc4");
            D.Push(0, 150, 1.06, 1.06, tilt); Head(p, ex, fr); D.Pop();
            D.Pop();
        }
        static void Paw2(double x, double y, string fur, bool strong = false) { double r = strong ? 15 : 12; D.Oval(x, y, r, r * 0.86, fur, K, 3.5); D.Line(x - r * 0.3, y - 1, x - r * 0.3, y + r * 0.6, K, 2.4); D.Line(x + r * 0.35, y - 1, x + r * 0.35, y + r * 0.6, K, 2.4); }
        static void Legs2(string c, double hem)
        {
            // pantalón corto por encima de las piernas
            FS(S("M0,404 L-62,404 C-68,440 -68,470 -66,{0} L-6,{1} L0,440 Z", hem, hem + 4), c);
        }

        // ------------------------------------------------------------ Ada Colau gigachad (700 x 790)
        public const double CW = 700, CH = 900;
        public static void Colau(char ex, int fr)
        {
            const string f = "#5a5a68", d = "#3f3f4c", l = "#8f8b94", sk = "#a49a9c"; D.Push(CW / 2, 92);
            FS("M18,560 C10,640 22,700 26,764 L112,764 C140,700 150,600 130,520 Z", d, 5); FS("M20,752 L116,752 C134,766 138,782 134,794 L20,794 Z", "#ffffff", 5); D.Sym("M20,786 L134,786", null, "#4fae54", 7); F("M-140,520 L140,520 L156,640 L16,650 L0,610 L-16,650 L-156,640 Z", "#4fae54", 5); L("M-148,620 L-18,630 M148,620 L18,630", "#ffffff", 5);
            F("M-150,196 C-250,204 -286,276 -236,350 C-200,410 -150,470 -138,540 L138,540 C150,470 200,410 236,350 C286,276 250,204 150,196 C80,170 -80,170 -150,196 Z", f, 5);
            F("M-104,178 L-84,268 C-60,300 60,300 84,268 L104,178 L150,196 C150,300 190,340 206,392 C170,440 148,490 140,540 L-140,540 C-148,490 -170,440 -206,392 C-190,340 -150,300 -150,196 Z", "#ffffff", 5);
            D.Path("M60,300 C120,330 130,420 100,540 L140,540 C148,490 170,440 206,392 C194,350 170,320 158,290 Z", "#22120830"); L("M-140,322 C-100,370 -30,368 0,330 C30,368 100,370 140,322 M0,330 L0,520 M-62,408 L-16,408 M16,408 L62,408 M-58,456 L-16,456 M16,456 L58,456", D.A(K, 0.35), 6); D.Out("SUPERILLA", 0, 372, 38, "#4fae54", K, 3.5);
            FS("M150,196 C236,176 306,214 306,290 C330,350 320,420 300,470 C296,520 280,560 254,566 C222,566 214,520 222,470 C196,420 190,330 206,290 C190,250 170,220 150,196 Z", f, 5); D.Sym("M262,230 C290,262 286,310 262,340 M236,356 C260,380 276,420 272,456 M214,280 C226,300 226,320 220,340", null, D.A(K, 0.5), 5); D.Sym("M286,240 C300,270 298,300 290,316", null, l, 6);
            FS("M214,520 C206,566 218,606 250,610 C286,608 296,566 290,520 C268,508 236,508 214,520 Z", d, 5); D.Sym("M232,580 L232,602 M250,582 L250,606 M268,580 L268,602", null, K, 4);
            F("M-70,150 L-90,200 C-40,226 40,226 90,200 L70,150 Z", d, 5);
            // cabeza
            F("M-66,20 C-74,-30 -40,-62 0,-62 C40,-62 74,-30 66,20 L82,34 L78,104 L62,150 L28,178 L-28,178 L-62,150 L-78,104 L-82,34 Z", f, 5); F("M-54,36 C-40,20 -14,26 0,38 C14,26 40,20 54,36 L62,92 L50,142 L24,166 L-24,166 L-50,142 L-62,92 Z", sk, 4); D.Path("M20,40 L54,36 L62,92 L50,142 L24,166 L0,166 C30,130 20,80 20,40 Z", "#1f120830"); L("M-56,104 L-40,140 M56,104 L40,140 M-46,84 L-30,100 M46,84 L30,100 M0,150 L0,166", D.A(K, 0.55), 5);
            F("M-66,16 C-74,-40 -46,-80 0,-80 C46,-80 74,-40 66,16 C58,-10 44,-24 30,-28 C10,-20 -30,-18 -48,-20 C-58,-12 -62,2 -66,16 Z", "#2f2a30", 5); L("M-44,-36 C-26,-58 16,-64 44,-42", "#6a6068", 5);
            L("M-56,34 L-10,40 M56,34 L10,40", K, 9);
            if (fr == 1) L("M-46,54 L-18,54 M18,54 L46,54", K, 5); else { D.Sym("M16,50 L48,47 L44,60 L20,61 Z", "#ffffff"); D.Oval(-32, 54, 6, 6.5, "#3a6a4a"); D.Oval(32, 54, 6, 6.5, "#3a6a4a"); D.Oval(-32, 54, 3, 3.4, "#120a16"); D.Oval(32, 54, 3, 3.4, "#120a16"); D.Sym("M13,49 L50,46", null, K, 5.5); }
            F("M-22,92 C-22,74 -10,70 0,78 C10,70 22,74 22,92 C14,102 -14,102 -22,92 Z", d, 4); D.Oval(-9, 91, 5, 3.6, K); D.Oval(9, 91, 5, 3.6, K);
            if (fr == 2) { F("M-26,122 Q0,116 26,120 Q22,142 0,142 Q-20,142 -26,122 Z", "#5a1a30", 4); D.Path("M-20,122 Q0,118 20,121 L18,127 L-18,128 Z", "#ffffff"); } else L("M-28,124 Q0,122 26,118 Q32,116 34,110", K, 5.5);
            if (ex == 'c') { D.Path("M40,44 l6,-14 l6,14 l14,6 l-14,6 l-6,14 l-6,-14 l-14,-6 Z", "#ffffff"); }
            D.Pop();
        }

        // ------------------------------------------------------------ Versiones en caché
        public static void DrawFigure(Personaje p, char ex, int fr, double cx, double top, double scale, bool dim = false, bool flip = false)
        {
            D.Push(cx, top, flip ? -scale : scale, scale);
            string k = "fig" + p.id + ex + fr + (dim ? "d" : "");
            Cache.Draw(k, -W / 2, 0, W, H, delegate
            {
                Figure(p, ex, fr);
                if (dim) Tinte(delegate { Figure(p, ex, fr); }, W, H, "#701a1030");
            });
            D.Pop();
        }
        // Tiñe la silueta de un dibujo con un color
        public static void Tinte(Action draw, double w, double h, string color)
        {
            System.Windows.Media.Imaging.RenderTargetBitmap b = new System.Windows.Media.Imaging.RenderTargetBitmap((int)Math.Ceiling(w * 1.5), (int)Math.Ceiling(h * 1.5), 144, 144, System.Windows.Media.PixelFormats.Pbgra32);
            System.Windows.Media.DrawingContext old = D.dc; System.Windows.Media.DrawingVisual v = new System.Windows.Media.DrawingVisual();
            using (System.Windows.Media.DrawingContext c = v.RenderOpen()) { D.dc = c; draw(); }
            D.dc = old; b.Render(v); b.Freeze(); System.Windows.Media.ImageBrush br = new System.Windows.Media.ImageBrush(b); br.Freeze(); D.dc.PushOpacityMask(br); D.Rect(0, 0, w, h, 0, color); D.dc.Pop();
        }
        public static void DrawColau(char ex, int fr, double cx, double top, double scale)
        {
            D.Push(cx, top, scale, scale); Cache.Draw("colau" + ex + fr, -CW / 2, 0, CW, CH, delegate { Colau(ex, fr); }); D.Pop();
        }
        public static void DrawHead(Personaje p, char ex, int fr, double cx, double cy, double scale)
        {
            D.Push(cx, cy, scale, scale); Cache.Draw("cab" + p.id + ex + fr, -150, -150, 300, 270, delegate { D.Push(150, 150); Head(p, ex, fr); D.Pop(); }); D.Pop();
        }
        // Muñeco para la vista desde arriba (120 x 130)
        public static void DrawChibi(Personaje p, char ex, double cx, double cy, double scale, double rot = 0, double step = 0)
        {
            D.Push(cx, cy, scale, scale, rot);
            for (int s = -1; s <= 1; s += 2) D.Oval(s * 9, 36 + Math.Sin(step + (s > 0 ? Math.PI : 0)) * 4, 7, 6, D.Mix(p.osc, K, 0.2), K, 3);
            Cache.Draw("chibi" + p.id + ex, -60, -80, 120, 130, delegate
            {
                D.Push(60, 80); FS("M8,10 L20,14 L24,26 L16,30 Z", p.fur, 3); F("M-15,4 L15,4 L17,22 L24,35 L-24,35 L-17,22 Z", p.ropa, 3.5); D.Path("M-19,24 L19,24 L24,35 L-24,35 Z", p.ropa2, K, 3); D.Push(0, -22, 0.42, 0.42); Head(p, ex, 0); D.Pop(); D.Pop();
            });
            D.Pop();
        }
    }
}
