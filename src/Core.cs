using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Arrumacos
{
    // ---------------------------------------------------------------- Dibujo
    public static class D
    {
        public static DrawingContext dc;
        public const string Ink = "#2a1b33";
        public const string Title = "Segoe UI Black";
        public const string Body = "Trebuchet MS";
        static readonly Dictionary<string, Geometry> geos = new Dictionary<string, Geometry>();
        static readonly Dictionary<string, SolidColorBrush> brushes = new Dictionary<string, SolidColorBrush>();
        static readonly Dictionary<string, Pen> pens = new Dictionary<string, Pen>();
        static readonly Dictionary<string, Brush> grads = new Dictionary<string, Brush>();
        static readonly Dictionary<string, FormattedText> texts = new Dictionary<string, FormattedText>();
        static readonly Dictionary<string, Geometry> outs = new Dictionary<string, Geometry>();
        static readonly Dictionary<string, Typeface> faces = new Dictionary<string, Typeface>();

        public static Geometry Geo(string s)
        {
            Geometry g;
            if (!geos.TryGetValue(s, out g))
            {
                if (geos.Count > 6000) geos.Clear();
                g = Geometry.Parse(s); g.Freeze(); geos[s] = g;
            }
            return g;
        }
        public static Color C(string hex) { return (Color)ColorConverter.ConvertFromString(hex); }
        public static SolidColorBrush B(string hex)
        {
            if (hex == null) return null;
            SolidColorBrush b;
            if (!brushes.TryGetValue(hex, out b)) { b = new SolidColorBrush(C(hex)); b.Freeze(); brushes[hex] = b; }
            return b;
        }
        public static string A(string hex, double a)
        {
            int v = (int)(Math.Max(0, Math.Min(1, a)) * 51) * 5;
            return "#" + v.ToString("x2") + hex.Substring(hex.Length - 6);
        }
        public static string Mix(string a, string b, double t)
        {
            Color x = C(a), y = C(b);
            return string.Format("#{0:x2}{1:x2}{2:x2}", (int)(x.R + (y.R - x.R) * t), (int)(x.G + (y.G - x.G) * t), (int)(x.B + (y.B - x.B) * t));
        }
        public static Pen P(string hex, double w)
        {
            if (hex == null || w <= 0) return null;
            string k = hex + "|" + w.ToString("0.0", CultureInfo.InvariantCulture);
            Pen p;
            if (!pens.TryGetValue(k, out p))
            {
                p = new Pen(B(hex), w); p.StartLineCap = p.EndLineCap = PenLineCap.Round; p.LineJoin = PenLineJoin.Round; p.Freeze(); pens[k] = p;
            }
            return p;
        }
        public static Brush Grad(string c1, string c2, bool horizontal = false)
        {
            string k = c1 + c2 + horizontal; Brush b;
            if (!grads.TryGetValue(k, out b)) { b = new LinearGradientBrush(C(c1), C(c2), horizontal ? 0 : 90); b.Freeze(); grads[k] = b; }
            return b;
        }
        public static Brush Radial(string c1, string c2)
        {
            string k = "r" + c1 + c2; Brush b;
            if (!grads.TryGetValue(k, out b)) { b = new RadialGradientBrush(C(c1), C(c2)); b.Freeze(); grads[k] = b; }
            return b;
        }
        public static void Path(string path, string fill, string stroke = null, double w = 0) { dc.DrawGeometry(B(fill), P(stroke, w), Geo(path)); }
        public static void PathB(string path, Brush fill, string stroke = null, double w = 0) { dc.DrawGeometry(fill, P(stroke, w), Geo(path)); }
        public static void Sym(string path, string fill, string stroke = null, double w = 0)
        {
            Path(path, fill, stroke, w); Push(0, 0, -1, 1); Path(path, fill, stroke, w); Pop();
        }
        public static void Limb(string path, double width, string color, double line = 4)
        {
            dc.DrawGeometry(null, P(Ink, width + line * 2), Geo(path));
            dc.DrawGeometry(null, P(color, width), Geo(path));
        }
        public static void Oval(double x, double y, double rx, double ry, string fill, string stroke = null, double w = 0)
        { dc.DrawEllipse(B(fill), P(stroke, w), new Point(x, y), rx, ry); }
        public static void OvalB(double x, double y, double rx, double ry, Brush fill) { dc.DrawEllipse(fill, null, new Point(x, y), rx, ry); }
        public static void Rect(double x, double y, double w, double h, double r, string fill, string stroke = null, double lw = 0)
        { dc.DrawRoundedRectangle(B(fill), P(stroke, lw), new Rect(x, y, Math.Max(0, w), Math.Max(0, h)), r, r); }
        public static void RectB(double x, double y, double w, double h, double r, Brush fill, string stroke = null, double lw = 0)
        { dc.DrawRoundedRectangle(fill, P(stroke, lw), new Rect(x, y, Math.Max(0, w), Math.Max(0, h)), r, r); }
        public static void Line(double x1, double y1, double x2, double y2, string c, double w) { dc.DrawLine(P(c, w), new Point(x1, y1), new Point(x2, y2)); }
        public static void Push(double x, double y, double sx = 1, double sy = 1, double rot = 0)
        {
            Matrix m = Matrix.Identity; m.Rotate(rot); m.Scale(sx, sy); m.Translate(x, y);
            dc.PushTransform(new MatrixTransform(m));
        }
        public static void Clip(string path) { dc.PushClip(Geo(path)); }
        public static void ClipRect(double x, double y, double w, double h) { dc.PushClip(new RectangleGeometry(new Rect(x, y, w, h))); }
        public static void Alpha(double a) { dc.PushOpacity(a); }
        public static void Pop() { dc.Pop(); }

        public static Typeface Face(string font, bool bold = false, bool ital = false)
        {
            string k = font + bold + ital; Typeface t;
            if (!faces.TryGetValue(k, out t))
            {
                t = new Typeface(new FontFamily(font + ", Segoe UI, Arial"), ital ? FontStyles.Italic : FontStyles.Normal, bold ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal);
                faces[k] = t;
            }
            return t;
        }
        public static FormattedText Make(string s, double size, string color, string font = null, bool bold = false, double maxW = 0, int align = 0, bool ital = false)
        {
#pragma warning disable 618
            FormattedText ft = new FormattedText(s ?? "", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Face(font ?? Body, bold, ital), size, B(color));
#pragma warning restore 618
            if (maxW > 0) { ft.MaxTextWidth = maxW; ft.TextAlignment = align == 1 ? TextAlignment.Center : align == 2 ? TextAlignment.Right : TextAlignment.Left; }
            return ft;
        }
        // align: 0 izquierda, 1 centro, 2 derecha (x es el ancla). Con maxW, x es el borde izquierdo de la caja.
        public static double Text(string s, double x, double y, double size, string color, int align = 0, string font = null, bool bold = false, double maxW = 0, bool ital = false)
        {
            string k = s + "|" + size + color + font + bold + maxW + align + ital; FormattedText ft;
            if (!texts.TryGetValue(k, out ft))
            {
                if (texts.Count > 700) texts.Clear();
                ft = Make(s, size, color, font, bold, maxW, align, ital); texts[k] = ft;
            }
            double px = x;
            if (maxW <= 0) px = align == 1 ? x - ft.Width / 2 : align == 2 ? x - ft.Width : x;
            dc.DrawText(ft, new Point(px, y));
            return ft.Height;
        }
        public static void Out(string s, double x, double y, double size, string fill, string stroke, double w, int align = 1, string font = null, double alpha = 1)
        {
            string k = s + "|" + size + align + font; Geometry g;
            if (!outs.TryGetValue(k, out g))
            {
                if (outs.Count > 500) outs.Clear();
                FormattedText ft = Make(s, size, "#ffffff", font ?? Title, true);
                g = ft.BuildGeometry(new Point(align == 1 ? -ft.Width / 2 : align == 2 ? -ft.Width : 0, 0)); g.Freeze(); outs[k] = g;
            }
            Push(x, y);
            if (alpha < 1) Alpha(alpha);
            dc.DrawGeometry(null, P(stroke, w * 2), g);
            dc.DrawGeometry(B(fill), null, g);
            if (alpha < 1) Pop();
            Pop();
        }
        public const string HeartPath = "M0,9 C-3,5 -10,1 -10,-4 C-10,-9 -3,-10 0,-5 C3,-10 10,-9 10,-4 C10,1 3,5 0,9 Z";
        public static void Heart(double x, double y, double s, string fill, string stroke = null, double w = 0, double rot = 0)
        {
            Push(x, y, s, s, rot); Path(HeartPath, fill, stroke, w / s); Pop();
        }
        public static void Dim(double a) { Rect(-400, -400, 2100, 1600, 0, A("#0d0714", a)); }
    }

    // ---------------------------------------------------------------- Caché de mapas de bits
    public static class Cache
    {
        class Item { public ImageSource img; public long used; }
        static readonly Dictionary<string, Item> items = new Dictionary<string, Item>();
        static long tick; public static double Scale = 1;
        public static void SetScale(double s)
        {
            s = Math.Max(0.5, Math.Min(2.5, Math.Ceiling(s * 4) / 4));
            if (Math.Abs(s - Scale) > 0.01) { Scale = s; items.Clear(); }
        }
        public static ImageSource Get(string key, double w, double h, Action draw)
        {
            Item it; tick++;
            if (!items.TryGetValue(key, out it))
            {
                if (items.Count > 90)
                {
                    foreach (string k in items.OrderBy(p => p.Value.used).Take(30).Select(p => p.Key).ToList()) items.Remove(k);
                }
                DrawingContext old = D.dc; DrawingVisual v = new DrawingVisual();
                using (DrawingContext c = v.RenderOpen()) { D.dc = c; draw(); }
                D.dc = old;
                RenderTargetBitmap b = new RenderTargetBitmap((int)Math.Ceiling(w * Scale), (int)Math.Ceiling(h * Scale), 96 * Scale, 96 * Scale, PixelFormats.Pbgra32);
                b.Render(v); b.Freeze();
                it = new Item(); it.img = b; items[key] = it;
            }
            it.used = tick; return it.img;
        }
        public static void Draw(string key, double x, double y, double w, double h, Action draw)
        {
            D.dc.DrawImage(Get(key, w, h, draw), new Rect(x, y, w, h));
        }
    }

    // ---------------------------------------------------------------- Entrada
    public static class In
    {
        static readonly HashSet<Key> down = new HashSet<Key>(), hit = new HashSet<Key>();
        public static Point M = new Point(-99, -99);
        public static bool MDown, MHit, RHit, MMoved;
        public static void KeyDown(Key k) { if (down.Add(k)) hit.Add(k); }
        public static void KeyUp(Key k) { down.Remove(k); }
        public static bool Down(params Key[] ks) { foreach (Key k in ks) if (down.Contains(k)) return true; return false; }
        public static bool Hit(params Key[] ks) { foreach (Key k in ks) if (hit.Contains(k)) return true; return false; }
        public static void Eat() { hit.Clear(); MHit = RHit = false; }
        public static void EndFrame() { hit.Clear(); MHit = RHit = MMoved = false; }
        public static void Release() { down.Clear(); MDown = false; }
    }

    // ---------------------------------------------------------------- Interfaz
    public static class UI
    {
        static int count, focus = -1, lastCount; static bool keyNav; static string dragging;
        public static void Begin()
        {
            lastCount = count; count = 0;
            if (In.MMoved) keyNav = false;
        }
        public static void Reset() { focus = -1; keyNav = false; dragging = null; }
        public static void Nav()
        {
            if (lastCount == 0) return;
            int d = 0;
            if (In.Hit(Key.Down, Key.Right, Key.Tab)) d = 1;
            if (In.Hit(Key.Up, Key.Left)) d = -1;
            if (d != 0) { focus = focus < 0 ? (d > 0 ? 0 : lastCount - 1) : (focus + d + lastCount) % lastCount; keyNav = true; Audio.Play("mueve"); }
        }
        public static bool Hover(double x, double y, double w, double h) { return !keyNav && In.M.X >= x && In.M.X < x + w && In.M.Y >= y && In.M.Y < y + h; }
        // Registra una zona pulsable. Devuelve true al activarse.
        public static bool Zone(double x, double y, double w, double h, out bool hot, bool enabled = true)
        {
            int id = enabled ? count++ : -1; hot = false;
            if (!enabled) return false;
            bool over = Hover(x, y, w, h); if (over && focus != id) { focus = id; }
            hot = over || (keyNav && focus == id);
            if ((over && In.MHit) || (keyNav && focus == id && In.Hit(Key.Enter, Key.Space))) { In.Eat(); Audio.Play("clic"); return true; }
            return false;
        }
        public static bool Button(string label, double x, double y, double w, double h, string color = "#e8457a", double size = 22, bool enabled = true)
        {
            bool hot; bool r = Zone(x, y, w, h, out hot, enabled);
            string c = enabled ? (hot ? D.Mix(color, "#ffffff", 0.22) : color) : "#5b5166";
            double o = hot ? -2 : 0;
            D.Rect(x, y + 5, w, h, 14, "#66160a20");
            D.Rect(x, y + o, w, h, 14, c, D.Ink, 4);
            D.Rect(x + 6, y + o + 5, w - 12, h * 0.36, 9, "#2affffff");
            D.Text(label, x + w / 2, y + o + h / 2 - size * 0.62, size, enabled ? "#ffffff" : "#a99fb3", 1, D.Body, true);
            return r;
        }
        public static double Slider(string id, string label, double v, double x, double y, double w)
        {
            D.Text(label, x, y - 28, 19, "#fff3e0", 0, D.Body, true);
            D.Text(((int)Math.Round(v * 100)) + "%", x + w, y - 28, 19, "#ffd36b", 2, D.Body, true);
            D.Rect(x, y, w, 14, 7, "#3b2a4a", D.Ink, 3); D.Rect(x, y, Math.Max(14, w * v), 14, 7, "#ff6f9c");
            D.Heart(x + w * v, y + 7, 1.7, "#ffffff", D.Ink, 3);
            if (In.MHit && Hover(x - 14, y - 12, w + 28, 38)) { dragging = id; In.MHit = false; }
            if (!In.MDown && dragging == id) { dragging = null; Audio.Play("clic"); }
            if (dragging == id) v = Math.Max(0, Math.Min(1, (In.M.X - x) / w));
            return v;
        }
        public static void Panel(double x, double y, double w, double h, string fill = "#f22b1c3d")
        {
            D.Rect(x, y + 7, w, h, 22, "#66000000"); D.Rect(x, y, w, h, 22, fill, "#ffd36b", 4); D.Rect(x + 7, y + 7, w - 14, h - 14, 16, null, "#33ffffff", 2);
        }
    }

    // ---------------------------------------------------------------- Escenas y bucle
    public abstract class Scene
    {
        public virtual void Enter() { }
        public virtual void Update(double dt) { }
        public abstract void Draw();
        public virtual bool CanPause { get { return false; } }
        public virtual void Bot(double dt) { }
        public virtual string Name { get { return GetType().Name; } }
    }

    public static class Game
    {
        public static readonly Random R = new Random();
        public static Scene Cur; static Scene next; static double fade = 1; public static double T; public static bool Paused; public static bool Bot;
        public static Action ToggleFull = delegate { }; public static Func<bool> IsFull = delegate { return false; }; public static Action Quit = delegate { };
        public static bool Busy { get { return next != null; } }
        public static void Go(Scene s) { if (next == null) next = s; }
        public static void Set(Scene s) { next = null; Cur = s; fade = 0; Paused = false; UI.Reset(); s.Enter(); }
        public static void Update(double dt)
        {
            T += dt;
            if (In.Hit(Key.F11)) ToggleFull();
            if (next != null)
            {
                fade += dt * 5; if (fade >= 1) { fade = 1; Cur = next; next = null; Paused = false; UI.Reset(); In.Eat(); Cur.Enter(); }
                return;
            }
            if (fade > 0) fade = Math.Max(0, fade - dt * 4);
            if (Cur == null) return;
            if (In.Hit(Key.Escape) && Cur.CanPause) { Paused = !Paused; UI.Reset(); Audio.Play("clic"); In.Eat(); Audio.Duck(Paused); }
            if (!Paused) { if (Bot) Cur.Bot(dt); Cur.Update(dt); }
        }
        public static void Draw()
        {
            UI.Begin(); UI.Nav();
            if (Cur != null)
            {
                if (Paused)
                {
                    bool h = In.MHit; bool d = In.MDown; Point m = In.M; In.MHit = false; In.M = new Point(-999, -999);
                    Cur.Draw(); In.M = m; In.MHit = h; In.MDown = d; UI.Begin(); PauseMenu();
                }
                else Cur.Draw();
            }
            if (fade > 0) D.Rect(-400, -400, 2100, 1600, 0, D.A("#120a1a", fade));
        }
        static void PauseMenu()
        {
            D.Dim(0.65); UI.Panel(390, 90, 500, 540); D.Out("PAUSA", 640, 108, 44, "#ffd36b", D.Ink, 5);
            Ajustes.Music = UI.Slider("m", "Música", Ajustes.Music, 450, 230, 380);
            Ajustes.Sfx = UI.Slider("s", "Sonidos", Ajustes.Sfx, 450, 300, 380); Audio.Apply();
            if (UI.Button("Continuar", 450, 345, 380, 52, "#3fa66b")) { Paused = false; Audio.Duck(false); Ajustes.Save(); }
            if (UI.Button(IsFull() ? "Pantalla completa: sí" : "Pantalla completa: no", 450, 409, 380, 52, "#5a6fd6")) ToggleFull();
            if (UI.Button("Guardar y volver al título", 450, 473, 380, 52, "#b0567f")) { Ajustes.Save(); Audio.Duck(false); Paused = false; Go(new Titulo()); }
            if (UI.Button("Guardar y salir del juego", 450, 537, 380, 52, "#7a4a8c")) { Ajustes.Save(); Quit(); }
        }
    }

    // ---------------------------------------------------------------- Ajustes, partidas y galería
    public static class Ajustes
    {
        public static double Music = 0.7, Sfx = 0.8; public static bool Full;
        public static string Dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EscanosYArrumacos");
        public static HashSet<string> Finales = new HashSet<string>();
        static string F(string n) { return System.IO.Path.Combine(Dir, n); }
        public static void Write(string name, string text)
        {
            try
            {
                Directory.CreateDirectory(Dir); string tmp = F(name + ".tmp"); File.WriteAllText(tmp, text, Encoding.UTF8);
                if (File.Exists(F(name))) File.Replace(tmp, F(name), null); else File.Move(tmp, F(name));
            }
            catch (Exception) { }
        }
        public static string Read(string name) { try { return File.Exists(F(name)) ? File.ReadAllText(F(name), Encoding.UTF8) : null; } catch (Exception) { return null; } }
        public static void Delete(string name) { try { File.Delete(F(name)); } catch (Exception) { } }
        public static Dictionary<string, string> Parse(string t)
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            if (t != null) foreach (string l in t.Split('\n')) { int i = l.IndexOf('='); if (i > 0) d[l.Substring(0, i).Trim()] = l.Substring(i + 1).Trim(); }
            return d;
        }
        static double Num(Dictionary<string, string> d, string k, double def)
        {
            double v; string s; return d.TryGetValue(k, out s) && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? Math.Max(0, Math.Min(1, v)) : def;
        }
        public static void Load()
        {
            Dictionary<string, string> d = Parse(Read("ajustes.txt"));
            Music = Num(d, "musica", 0.7); Sfx = Num(d, "sonidos", 0.8); Full = Num(d, "completa", 0) > 0.5;
            string g = Read("galeria.txt"); if (g != null) foreach (string l in g.Split('\n')) if (l.Trim().Length > 0) Finales.Add(l.Trim());
        }
        public static void Save()
        {
            Write("ajustes.txt", string.Format(CultureInfo.InvariantCulture, "musica={0:0.00}\nsonidos={1:0.00}\ncompleta={2}\n", Music, Sfx, Full ? 1 : 0));
        }
        public static void Unlock(string yo, string tu, int fin)
        {
            if (Finales.Add(yo + ">" + tu + ">" + fin)) Write("galeria.txt", string.Join("\n", Finales.ToArray()));
        }
        public static bool Has(string yo, string tu, int fin) { return Finales.Contains(yo + ">" + tu + ">" + fin); }
    }

    public class Partida
    {
        public const int Slots = 6;
        public int slot; public string yo, tu; public int cap, paso, cor = 1; public int[] elec = { -1, -1, -1, -1, -1, -1, -1 }; public int[] mini = { -1, -1, -1, -1, -1, -1, -1 };
        public List<int> mejoras = new List<int>(); public string fecha = ""; public int final = -1; public bool replay;
        public Personaje Yo { get { return Elenco.Get(yo); } }
        public Personaje Tu { get { return Elenco.Get(tu); } }
        public void Suma(int d) { cor = Math.Max(0, Math.Min(10, cor + d)); }
        public int CalculaFinal() { return cor >= 7 ? 0 : cor >= 4 ? 1 : 2; }
        static string J(IEnumerable<int> l) { return string.Join(",", l.Select(i => i.ToString()).ToArray()); }
        static List<int> U(string s) { return s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => int.Parse(x)).ToList(); }
        public string Serialize()
        {
            return "version=1\nyo=" + yo + "\ntu=" + tu + "\ncap=" + cap + "\npaso=" + paso + "\ncor=" + cor + "\nelec=" + J(elec) + "\nmini=" + J(mini) + "\nmejoras=" + J(mejoras) + "\nfinal=" + final + "\nfecha=" + fecha + "\n";
        }
        public void Guardar()
        {
            if (slot <= 0 || replay) return;
            fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture); Ajustes.Write("partida" + slot + ".txt", Serialize());
        }
        public static Partida Parse(string t, int slot)
        {
            try
            {
                Dictionary<string, string> d = Ajustes.Parse(t); if (!d.ContainsKey("yo")) return null;
                Partida p = new Partida(); p.slot = slot; p.yo = d["yo"]; p.tu = d["tu"];
                if (Elenco.Get(p.yo) == null || Elenco.Get(p.tu) == null || p.yo == p.tu) return null;
                p.cap = Math.Max(0, Math.Min(6, int.Parse(d["cap"]))); p.paso = Math.Max(0, int.Parse(d["paso"])); p.cor = Math.Max(0, Math.Min(10, int.Parse(d["cor"])));
                List<int> e = U(d["elec"]), m = U(d["mini"]); for (int i = 0; i < 7; i++) { p.elec[i] = Math.Max(-1, Math.Min(2, e[i])); p.mini[i] = Math.Max(-1, Math.Min(1, m[i])); }
                p.mejoras = U(d["mejoras"]).Where(x => x >= 0 && x < 8).ToList(); p.final = Math.Max(-1, Math.Min(2, int.Parse(d["final"]))); p.fecha = d["fecha"]; return p;
            }
            catch (Exception) { return null; }
        }
        public static Partida Cargar(int slot) { string t = Ajustes.Read("partida" + slot + ".txt"); return t == null ? null : Parse(t, slot); }
    }
}
