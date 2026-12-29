using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Arrumacos
{
    // Comprobaciones internas: textos, equilibrio del combate, láminas y partida automática.
    public static class Pruebas
    {
        static string dir; static StreamWriter log;
        static void L(string f, params object[] a) { log.WriteLine(a.Length == 0 ? f : string.Format(CultureInfo.InvariantCulture, f, a)); log.Flush(); }
        public static int Run(string[] a)
        {
            dir = a.Length > 1 ? Path.GetFullPath(a[1]) : Path.Combine(Path.GetTempPath(), "arrumacos-pruebas"); Directory.CreateDirectory(dir); Ajustes.Dir = Path.Combine(dir, "datos"); Ajustes.Finales.Clear();
            using (log = new StreamWriter(Path.Combine(dir, a[0].Trim('-') + ".log"), false, Encoding.UTF8))
            {
                try
                {
                    switch (a[0]) { case "--textos": return Texto(); case "--combate": return Combates(a.Length > 2 ? int.Parse(a[2]) : 20); case "--laminas": return Laminas(a.Length > 2 ? a[2] : null); case "--auto": return Auto(a[2], a[3], a.Length > 4 ? a[4] : "bien", a.Length > 5 ? int.Parse(a[5]) : 1); case "--audio": return Sonido(); case "--guardado": return Guardado(); case "--entrada": return Entrada(); case "--icono": return Icono(a[2]); case "--minis": return Minis(a.Length > 2 ? int.Parse(a[2]) : 5); }
                    return 2;
                }
                catch (Exception e) { L("EXCEPCIÓN {0}", e.ToString().Replace("{", "(").Replace("}", ")")); return 3; }
            }
        }
        static List<Personaje> Con { get { return Elenco.Todos.Where(p => Textos.Tiene(p.id)).ToList(); } }

        static int Texto()
        {
            int bad = 0, n = 0; double maxH = 0; HashSet<string> vistos = new HashSet<string>(); Dictionary<string, string> dup = new Dictionary<string, string>();
            Action<string, string> err = delegate(string w, string m) { bad++; L("ERROR " + w.Replace("{", "(").Replace("}", ")") + ": " + m.Replace("{", "(").Replace("}", ")")); };
            foreach (Personaje p in Con) foreach (string k in Textos.Claves)
                {
                    string s = Textos.De(p.id, k); if (string.IsNullOrEmpty(s)) { err(p.id + "." + k, "falta"); continue; } if (k[0] == 'm') { if (!Regex.IsMatch(s, "^[DTP]-[DTP]$") || s[0] == s[2]) err(p.id + "." + k, "tono inválido " + s); continue; }
                    string o; if (k[0] != 'm' && dup.TryGetValue(s, out o)) err(p.id + "." + k, "repetido con " + o); dup[s] = p.id + "." + k; if (Regex.IsMatch(s, "[\u0400-\u04FF]")) err(p.id + "." + k, "carácter raro");
                }
            foreach (Personaje p in Con) foreach (string k in Textos.Per[p.id].Keys) if (Array.IndexOf(Textos.Claves, k) < 0) err(p.id + "." + k, "clave desconocida");
            foreach (string[] d in Textos.Debate) if (d.Length != 4 || d.Any(x => x.Length == 0)) err("debate", d[0]); else for (int i = 1; i < 4; i++) if (D.Make(d[i], 20, "#ffffff", D.Body, false, 530).Height > 72) err("debate largo", d[i]);
            int pares = 0;
#if !BASE
            foreach (Personaje t in Con) foreach (int cor in new[] { 3, 8 }) { Partida p = P(t.id == "rajoy" ? "ayuso" : "rajoy", t.id, 6, cor); foreach (Mini m in new Mini[] { new Debate(p), new Baile(p), new Canas(p), new Sigilo(p), new Combate(p, false), new Combate(p, true) }) foreach (string s in m.Ayuda) if (D.Make(s, 20, "#ffffff", D.Body, false, Mini.AnchoAyuda).Height > 34) err(m.Titulo, "ayuda en dos líneas: " + s); }
#endif
            foreach (Personaje y in Con) foreach (Personaje t in Con)
                {
                    if (y == t) continue; pares++; if (Textos.Pareja(y.id, t.id).Count(x => x.StartsWith("1 ")) < 2 || Textos.Pareja(y.id, t.id).Count(x => x.StartsWith("2 ")) < 2) err(y.id + "+" + t.id, "faltan líneas de pareja");
                    foreach (string s in Textos.Pareja(y.id, t.id)) { int i = s.IndexOf(':'); if (i < 3 || (s.Substring(2, i - 2) != y.id && s.Substring(2, i - 2) != t.id)) err(y.id + "+" + t.id, "voz ajena: " + s); }
                    for (int e = 0; e < 3; e++) for (int m = 0; m < 2; m++)
                        {
                            Partida p = new Partida(); p.yo = y.id; p.tu = t.id; for (int c = 0; c < 7; c++) { p.elec[c] = e; p.mini[c] = m; }
                            List<string> secs = Guion.Caps.Select(c => "cap" + c).ToList(); secs.AddRange(new[] { "fin0", "fin1", "fin2" });
                            foreach (string sec in secs)
                            {
                                p.cap = sec.StartsWith("cap") ? sec[3] - '0' : 6; List<Paso> ps = Guion.Lineas(p, sec); n += ps.Count;
                                foreach (Paso q in ps) { if (q.txt == null || "PNMC".IndexOf(q.t) < 0) continue; string k = q.t + q.txt; if (q.t == 'P' && "nsetc".IndexOf(q.ex) < 0) err(sec, "expresión " + q.ex + " en " + q.txt); if (!vistos.Add(k)) continue; if (Regex.IsMatch(q.txt, @"[{}|\[\]]") || q.txt.Length < 3) err(sec, "marca sin resolver: " + q.txt); double h = D.Make(q.txt, 25, "#ffffff", D.Body, q.t == 'C', 1020).Height; maxH = Math.Max(maxH, h); if (h > 122) err(sec, "no cabe: " + q.txt); }
                                if (sec.StartsWith("cap") && p.cap < 6) for (int i = 0; i < 3; i++) { double h = D.Make(Guion.Opcion(p, p.cap, i), 22, "#ffffff", D.Body, false, 710).Height; if (h > 84) err("opción", Guion.Opcion(p, p.cap, i)); }
                            }
                        }
                    // corazones: mejor, neutro y peor camino
                    foreach (int modo in new[] { 1, 0, -1 }) { Partida p = new Partida(); p.yo = y.id; p.tu = t.id; foreach (int c in Guion.Caps) { if (c < 6) p.Suma(modo); if (c > 0) p.Suma(modo == 1 ? 1 : modo == 0 ? 1 : 0); } int f = p.CalculaFinal(); int esp = modo == 1 ? 0 : modo == 0 ? 1 : 2; if (Guion.Caps.Length == 7 && f != esp && !(modo == 0 && f == 0)) err(y.id + "+" + t.id, "final " + f + " con modo " + modo); }
                }
            L("Personajes {0}, parejas {1}, líneas únicas {2}, altura máxima {3:0} px, errores {4}", Con.Count, pares, vistos.Count, maxH, bad); return bad == 0 ? 0 : 1;
        }
        static int Combates(int n)
        {
            foreach (bool jefe in new[] { false, true })
            {
                int win = 0; double ts = 0, hp = 0; int[] muere = new int[7];
                for (int s = 0; s < n; s++)
                {
                    Partida p = new Partida(); p.yo = "sanchez"; p.tu = "feijoo"; p.replay = true; p.cor = 7; if (jefe) p.mejoras.AddRange(new[] { 1, 5, 2, 0, 3 }.Select((x, i) => (x + s * (i + 1)) % 8)); Combate c = new Combate(p, jefe, 1000 + s); c.Enter(); double t = 0; c.Done = delegate { }; In.Release();
                    while (t < 900 && c.Phase != 2) { c.Simular(1 / 60.0); t += 1 / 60.0; } if (c.Won) { win++; hp += c.Hp; } else muere[c.Ola]++; ts += t; if (c.Phase != 2) L("semilla {0}: sin terminar", s);
                }
                L("{0}: gana {1}/{2}, duración media {3:0} s, vida final media {4:0}, muertes por oleada {5}", jefe ? "Jefe final" : "Oleadas 1-5", win, n, ts / n, win > 0 ? hp / win : 0, string.Join(",", muere.Select(x => x.ToString()).ToArray()));
            }
            In.Release(); return 0;
        }
        static int Minis(int n)
        {
#if !BASE
            Func<Partida, Mini>[] f = { p => new Debate(p), p => new Baile(p), p => new Canas(p), p => new Sigilo(p) };
            foreach (Func<Partida, Mini> g in f) { int win = 0; double ts = 0; string nm = ""; for (int s = 0; s < n; s++) { Partida p = new Partida(); p.yo = "rajoy"; p.tu = "ayuso"; Mini m = g(p); nm = m.Titulo; m.Enter(); double t = 0; In.Release(); while (t < 300 && m.Phase != 2) { m.Bot(1 / 60.0); m.Update(1 / 60.0); In.EndFrame(); t += 1 / 60.0; } if (m.Won) win++; ts += t; } L("{0}: gana {1}/{2}, media {3:0} s", nm, win, n, ts / n); }
#endif
            return 0;
        }
        static int Guardado()
        {
            int bad = 0; Partida p = new Partida(); p.slot = 1; p.yo = Con[0].id; p.tu = Con[1].id; p.cap = Guion.Caps[1]; p.paso = 7; p.cor = 5; p.elec[0] = 2; p.mini[1] = 1; p.mejoras.AddRange(new[] { 1, 1, 6 }); p.Guardar(); Partida q = Partida.Cargar(1); if (q == null || q.Serialize() != p.Serialize()) { bad++; L("ERROR ida y vuelta"); }
            foreach (string mal in new[] { "", "yo=pepe\ntu=ayuso", "yo=sanchez\ntu=sanchez\ncap=1", "basura", p.Serialize().Replace("cap=1", "cap=x"), p.Serialize().Substring(0, 40) }) { Ajustes.Write("partida2.txt", mal); if (Partida.Cargar(2) != null) { bad++; L("ERROR acepta partida dañada: " + mal.Replace("\n", " / ")); } }
            // cada línea de la historia se puede guardar y recuperar en el mismo punto
            Partida r = new Partida(); r.yo = Con[1].id; r.tu = Con[2].id; r.slot = 3; foreach (int c in Guion.Caps) { r.cap = c; r.elec[c] = 0; r.mini[c] = 1; List<Paso> l = Guion.Capitulo(r); for (int i = 0; i < l.Count; i++) { r.paso = i; r.Guardar(); Partida z = Partida.Cargar(3); List<Paso> l2 = Guion.Capitulo(z); if (l2.Count != l.Count || l2[z.paso].txt != l[i].txt) { bad++; L("ERROR al recuperar cap {0} paso {1}", c, i); } } }
            Ajustes.Unlock("sanchez", "feijoo", 0); Ajustes.Finales.Clear(); Ajustes.Load(); if (!Ajustes.Has("sanchez", "feijoo", 0)) { bad++; L("ERROR galería"); } L("Guardado: errores {0}", bad); return bad;
        }
        static int Sonido()
        {
            int bad = 0; foreach (string s in Musica.Todas) { Song g = Musica.Make(s); double sum = 0, pk = 0; for (int i = 0; i < g.Len; i++) { sum += g.L[i] * g.L[i]; pk = Math.Max(pk, Math.Abs(g.L[i])); if (float.IsNaN(g.L[i])) { bad++; break; } } L("{0}: {1:0.0} s, RMS {2:0.000}, pico {3:0.00}", s, g.Len / 44100.0, Math.Sqrt(sum / g.Len), pk); if (pk < 0.3) bad++; }
            foreach (KeyValuePair<string, float[]> k in Synth.Effects()) if (k.Value.Max() < 0.05) { bad++; L("efecto mudo " + k.Key); } L("Audio: errores {0}", bad); return bad;
        }
        public static void Shot(string name) { Save(Path.Combine(dir, name + ".png"), 1280, 720, delegate { D.Rect(0, 0, 1280, 720, 0, "#000000"); Game.Draw(); }); }
        static void Save(string file, int w, int h, Action draw)
        {
            DrawingVisual v = new DrawingVisual(); using (DrawingContext c = v.RenderOpen()) { D.dc = c; draw(); } RenderTargetBitmap b = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32); b.Render(v); PngBitmapEncoder e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b)); using (FileStream f = File.Create(file)) e.Save(f);
        }
        static void Pasa(double s) { for (double t = 0; t < s; t += 1 / 60.0) { Game.Update(1 / 60.0); In.EndFrame(); } }
        static Partida P(string yo, string tu, int cap, int cor) { Partida p = new Partida(); p.yo = yo; p.tu = tu; p.cap = cap; p.cor = cor; p.replay = true; for (int i = 0; i < cap; i++) { p.elec[i] = 0; p.mini[i] = 1; } return p; }
        static void Hasta(Novela n, Func<Paso, bool> f) { int g = 0; while (g++ < 200 && n.Actual != null && !f(n.Actual)) { if (n.Actual.t == 'E' || n.Actual.t == 'G' || n.Actual.t == 'Z') break; if (n.Actual.t == 'K') Pasa(0.4); n.Bot(1); } Pasa(8); }
        static int Laminas(string solo)
        {
            Cache.SetScale(1); Action<string, Scene, double> S = delegate(string nm, Scene s, double t) { if (solo != null && nm.IndexOf(solo) < 0) return; In.Release(); In.M = new Point(-99, -99); Game.Set(s); Pasa(t); Shot(nm); L(nm); }; string A = Con[0].id, B = Con[1].id, C = Con[2].id, E = Con[Con.Count - 1].id;
            S("01aviso", new Aviso(), 1); S("02titulo", new Titulo(), 2); Partida g = P(A, B, 1, 6); g.replay = false; g.slot = 1; g.Guardar(); g = P(E, C, 5, 8); g.replay = false; g.slot = 2; g.Guardar(); S("03ranuras", new Ranuras(true), 1); S("04eleccion", new Eleccion(3), 1); S("05opciones", new Opciones(), 1);
            Action<string, Partida, Func<Paso, bool>> N = delegate(string nm, Partida p, Func<Paso, bool> f) { if (solo != null && nm.IndexOf(solo) < 0) return; In.Release(); In.M = new Point(-99, -99); Novela n = new Novela(p); Game.Set(n); Hasta(n, f); Shot(nm); L(nm); };
            N("10apagon", P(A, B, 0, 1), q => q.t == 'M' && q.txt.Contains("apagón")); N("11cameo", P(C, E, 0, 1), q => q.t == 'P'); N("12opciones", P(A, B, 0, 1), q => q.t == 'E'); N("13cap1", P(E, C, 1, 4), q => q.t == 'P' && q.who == C); S("14carta", new Novela(P(A, B, 1, 3)), 1.2);
            if (Guion.Caps.Length == 7) { N("15salon", P(A, B, 2, 5), q => q.t == 'P' && q.who == B); N("16cantina", P(B, A, 3, 5), q => q.t == 'P' && q.who == A); N("17armario", P(C, E, 4, 6), q => q.t == 'P' && q.who == C); N("18despacho", P(E, A, 5, 7), q => q.t == 'P' && q.who == A); N("19colau", P(A, E, 6, 7), q => q.t == 'C' && q.txt.Contains("superilla")); }
            for (int f = 0; f < 3; f++) { Partida p = P(f == 0 ? A : C, f == 0 ? B : E, 6, 9 - f * 4); p.final = f; N("2" + f + "final", p, q => q.t == 'Z'); if (f == 0 && (solo == null || "20final".Contains(solo))) { p.paso = 0; Novela n = new Novela(p); Game.Set(n); Hasta(n, q => q.t == 'P'); Shot("20bfinal"); } }
            Ajustes.Unlock(A, B, 0); Ajustes.Unlock(A, B, 1); Ajustes.Unlock(C, A, 2); S("23galeria", new Galeria(), 1);
            S("30debate", new Debate(P(A, B, 1, 3)), 0.5); if (solo == null || "31debate".Contains(solo)) { Debate d = new Debate(P(C, E, 1, 3)); Game.Set(d); Pasa(0.5); d.Bot(1); Pasa(1); d.Bot(1); Pasa(0.2); Shot("31debate"); }
            Action<string, bool, Func<Combate, double, bool>> K = delegate(string nm, bool jefe, Func<Combate, double, bool> f) { if (solo != null && nm.IndexOf(solo) < 0) return; Partida p = P(A, B, jefe ? 6 : 5, 8); if (jefe) p.mejoras.AddRange(new[] { 1, 3, 3, 5, 2 }); Combate c = new Combate(p, jefe, 7); Game.Set(c); Game.Bot = true; double t = 0; while (t < 400 && !f(c, t)) { Game.Update(1 / 60.0); In.EndFrame(); t += 1 / 60.0; } Shot(nm); L(nm); Game.Bot = false; In.Release(); };
            K("40intro", false, (c, t) => t > 0.2); K("41ola1", false, (c, t) => t > 5); K("42mejora", false, (c, t) => c.EnMejora); K("43ola4", false, (c, t) => c.Ola == 4 && c.Vivos > 8); K("44jefe5", false, (c, t) => c.Ola == 5 && c.BossHp < 800 && c.BossHp > 0); K("45colau", true, (c, t) => t > 5.2); K("46colau2", true, (c, t) => c.BossHp < 950); K("47especial", true, (c, t) => c.Corte);
            if (solo == null || "48pausa".Contains(solo)) { Game.Paused = true; Shot("48pausa"); Game.Paused = false; }
            In.Release();
#if !BASE
            Action<string, Func<Partida, Mini>, double> J = delegate(string nm, Func<Partida, Mini> f, double t) { if (solo != null && nm.IndexOf(solo) < 0) return; Mini m = f(P(A, E, 2, 5)); Game.Set(m); Game.Bot = t > 0; Pasa(Math.Max(0.5, t)); Shot(nm); L(nm); Game.Bot = false; In.Release(); };
            J("50baile", p => new Baile(p), 0); J("51baile", p => new Baile(p), 16); J("52canas", p => new Canas(p), 0); J("53canas", p => new Canas(p), 6.3); J("56canas", p => new Canas(p), 0.95); J("54sigilo", p => new Sigilo(p), 0); J("55sigilo", p => new Sigilo(p), 7);
#endif
            return 0;
        }
        // Abre la ventana real y juega sola hasta un final
        static int Auto(string yo, string tu, string modo, int vel)
        {
            if (vel == 1) Audio.Start(); Mini.BotPierde = modo == "mal"; Application app = new Application(); Ventana v = new Ventana(); v.Vel = vel; Game.Bot = true; Partida p = new Partida(); p.slot = 1; p.yo = yo; p.tu = tu; p.cap = Guion.Caps[0]; Game.Set(new Novela(p)); double t0 = Game.T; string prev = ""; int n = 0; double finT = 0; float pico = 0; System.Diagnostics.Stopwatch real = System.Diagnostics.Stopwatch.StartNew();
            if (modo == "mal") Novela.BotElige = delegate(Partida q) { int w = 0; for (int i = 0; i < 3; i++) if (Guion.Valor(q, q.cap, i) < Guion.Valor(q, q.cap, w)) w = i; return w; };
            app.DispatcherUnhandledException += delegate(object o, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) { L("EXCEPCIÓN " + e.Exception.ToString().Replace("{", "(").Replace("}", ")")); e.Handled = true; app.Shutdown(3); };
            v.Tras = delegate
            {
                pico = Math.Max(pico, Audio.Peak); string s = Game.Cur.Name + ":" + (Game.Cur is Novela ? ((Novela)Game.Cur).p.cap.ToString() : ""); if (s != prev) { L("{0:0.0}s {1} corazones={2}", real.Elapsed.TotalSeconds, s, p.cor); prev = s; } Novela nv = Game.Cur as Novela;
                if (nv != null && nv.FinT > 3) { if (finT == 0) { finT = 1; Shot("auto-" + yo + "-" + tu); List<double> d = v.Dts.Skip(30).OrderBy(x => x).ToList(); L("Final {0} con {1} corazones, mejoras {2}", nv.p.final, nv.p.cor, nv.p.mejoras.Count); L("Fotogramas {0}, media {1:0.0} fps, percentil 99 {2:0.0} ms, peor {3:0.0} ms, audio {4}, pico {5:0.00}", v.Frames, 1 / d.Average(), d[(int)(d.Count * 0.99)] * 1000, d[d.Count - 1] * 1000, Audio.HasDevice ? "con dispositivo" : "sin dispositivo", pico); n = 1; app.Dispatcher.BeginInvoke(new Action(v.Close)); } }
                if (real.Elapsed.TotalSeconds > 900) { L("TIEMPO AGOTADO en " + s); app.Shutdown(4); }
            };
            app.Run(v); return n == 1 ? 0 : 4;
        }
        // Maneja la ventana real con mensajes de teclado y ratón de Windows, sin el piloto automático
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, int[] r);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetCursorPos(int[] p); [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr z, int x, int y, int w, int hh, int f);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr WindowFromPoint(long p); [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n); [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
        // Entrega a WPF un evento de ratón en la posición actual del cursor, aunque otra ventana lo tape
        static void Raton(Window v, int accion)
        {
            System.Reflection.BindingFlags bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance; System.Reflection.Assembly a = typeof(InputManager).Assembly; PresentationSource src = PresentationSource.FromVisual(v); int[] q = new int[2]; GetCursorPos(q); Point z = src.CompositionTarget.TransformToDevice.Transform(((FrameworkElement)src.RootVisual).PointFromScreen(new Point(q[0], q[1])));
            object rep = Activator.CreateInstance(a.GetType("System.Windows.Input.RawMouseInputReport"), bf, null, new object[] { InputMode.Foreground, Environment.TickCount, src, Enum.ToObject(a.GetType("System.Windows.Input.RawMouseActions"), accion), (int)z.X, (int)z.Y, 0, IntPtr.Zero }, null); InputEventArgs e = (InputEventArgs)Activator.CreateInstance(a.GetType("System.Windows.Input.InputReportEventArgs"), bf, null, new object[] { Mouse.PrimaryDevice, rep }, null);
            e.RoutedEvent = (RoutedEvent)typeof(InputManager).GetField("PreviewInputReportEvent", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null); InputManager.Current.ProcessInput(e);
        }
        static int Entrada()
        {
            Audio.Start(); Application app = new Application(); Ventana v = new Ventana(); Game.Set(new Aviso()); IntPtr h = IntPtr.Zero; int bad = 0, i = 0, tries = 0; double espera = 1.2; System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew(); double sig = 0;
            Action<int> K = delegate(int vk) { PostMessage(h, 0x100, (IntPtr)vk, (IntPtr)1); PostMessage(h, 0x101, (IntPtr)vk, unchecked((IntPtr)(int)0xC0000001)); }; Func<string> C = delegate { return Game.Busy ? "" : Game.Cur.Name; }; Func<Novela> N = delegate { return Game.Cur as Novela; }; string guardado = ""; double x0 = -1; Func<Point, Point> aVirtual = delegate(Point q) { Lienzo l = (Lienzo)v.Content; Point z = l.PointFromScreen(q); return new Point((z.X - l.OX) / l.S, (z.Y - l.OY) / l.S); }; Func<Point> cur = delegate { int[] q = new int[2]; GetCursorPos(q); return new Point(q[0], q[1]); };
            Action<double, double> Lleva = delegate(double vx, double vy) { Lienzo l = (Lienzo)v.Content; Point z = l.PointToScreen(new Point(l.OX + vx * l.S, l.OY + vy * l.S)), q = cur(); double d = PresentationSource.FromVisual(v).CompositionTarget.TransformToDevice.M11; v.Left += (q.X - z.X) / d; v.Top += (q.Y - z.Y) / d; v.UpdateLayout(); Raton(v, 0x12); }; Action Clic = delegate { Raton(v, 0x40); Raton(v, 0x80); }; Func<double, double, bool> Sobre = delegate(double vx, double vy) { Point q = aVirtual(cur()); L("   cursor {0:0},{1:0} juego {2:0},{3:0}", q.X, q.Y, In.M.X, In.M.Y); Point z = cur(); IntPtr w = WindowFromPoint(((long)(uint)(int)z.Y << 32) | (uint)(int)z.X); StringBuilder sc = new StringBuilder(200); GetClassName(w, sc, 200); FrameworkElement el = (FrameworkElement)v.Content; L("   ventana bajo el cursor: {0} ({1}); impacto {2}; ratón sobre {3}", w == h ? "el juego" : "otra", sc.ToString().Split((char)59)[0], el.InputHitTest(el.PointFromScreen(z)), Mouse.DirectlyOver); return Math.Abs(In.M.X - vx) < 4 && Math.Abs(In.M.Y - vy) < 4; }; bool corta = Environment.GetCommandLineArgs().Length > 3; int[] rc = new int[4];
            List<Tuple<string, int, Action, Func<bool>>> s = new List<Tuple<string, int, Action, Func<bool>>>(); Action<string, int, Action, Func<bool>> A = delegate(string n, int max, Action a, Func<bool> f) { s.Add(Tuple.Create(n, max, a, f)); };
            A("la ventana cabe en su monitor", 1, delegate { }, delegate { GetWindowRect(h, rc); int[] mo = v.Monitor(); L("   ventana {0},{1}-{2},{3} zona útil {4},{5}-{6},{7}", rc[0], rc[1], rc[2], rc[3], mo[5], mo[6], mo[7], mo[8]); return rc[0] >= mo[5] && rc[1] >= mo[6] && rc[2] <= mo[7] && rc[3] <= mo[8]; }); A("ratón: la ventana va bajo el cursor", 3, delegate { Lleva(640, 596); }, delegate { return Sobre(640, 596); }); A("ratón: clic en Entendido", 2, Clic, delegate { return C() == "Titulo"; });
            A("ratón: sobre Opciones", 3, delegate { Lleva(640, 461); }, delegate { return Sobre(640, 461); }); A("ratón: clic en Opciones", 2, Clic, delegate { return C() == "Opciones"; });
            A("ratón: sobre Pantalla completa", 3, delegate { Lleva(640, 395); }, delegate { return Sobre(640, 395); }); A("ratón: clic en Pantalla completa", 1, Clic, delegate { return Game.IsFull(); }); A("F11 vuelve a la ventana", 1, delegate { K(0x7A); }, delegate { return !Game.IsFull(); });
            A("ratón: sobre Volver", 3, delegate { Lleva(640, 576); }, delegate { return Sobre(640, 576); }); A("ratón: clic en Volver", 2, Clic, delegate { return C() == "Titulo"; });
            A("título: flecha e Intro abren las ranuras", 1, delegate { K(0x28); }, delegate { return true; }); A("ranuras", 1, delegate { K(0x0D); }, delegate { return C() == "Ranuras"; });
            A("ranura 1", 1, delegate { K(0x28); }, delegate { return true; }); A("pantalla de elección", 1, delegate { K(0x0D); }, delegate { return C() == "Eleccion"; });
            A("elijo a Sánchez", 1, delegate { K(0x28); }, delegate { return true; }); A("confirmo", 1, delegate { K(0x0D); }, delegate { return C() == "Eleccion"; }); A("bajo a la segunda ficha", 1, delegate { K(0x28); }, delegate { return true; }); A("empieza la historia", 1, delegate { K(0x0D); }, delegate { return N() != null && N().p.yo == "sanchez" && N().p.tu != "sanchez"; });
            A("espacio avanza hasta la decisión", 120, delegate { K(0x20); }, delegate { return N() != null && N().Actual != null && N().Actual.t == 'E'; });
            A("F11 pone pantalla completa", 1, delegate { K(0x7A); }, delegate { GetWindowRect(h, rc); int[] mo = v.Monitor(); L("   ventana {0},{1}-{2},{3} monitor {4},{5}-{6},{7}", rc[0], rc[1], rc[2], rc[3], mo[1], mo[2], mo[3], mo[4]); Foto(v, "ventana-completa"); return Game.IsFull() && rc[0] <= mo[1] && rc[1] <= mo[2] && rc[2] >= mo[3] && rc[3] >= mo[4]; });
            A("F11 la quita", 1, delegate { K(0x7A); }, delegate { Foto(v, "ventana-normal"); return !Game.IsFull() && v.WindowState == WindowState.Normal; });
            A("elijo respuesta con el teclado", 3, delegate { K(0x31); }, delegate { return N() != null && N().p.elec[0] >= 0 && N().Actual.t != 'E'; });
            A("sigo hasta el debate", 150, delegate { if (N() != null && N().Actual != null && N().Actual.t == 'E') K(0x32); else K(0x20); }, delegate { return C() == "Debate"; });
            A("empiezo el debate", 3, delegate { K(0x0D); }, delegate { return ((Mini)Game.Cur).Phase == 1; }); A("Esc pausa", 1, delegate { K(0x1B); }, delegate { return Game.Paused; }); A("Esc reanuda", 1, delegate { K(0x1B); }, delegate { return !Game.Paused; });
            A("contesto con el 1 hasta el resultado", 90, delegate { K(0x31); }, delegate { return ((Mini)Game.Cur).Phase == 2; });
#if !BASE
            A("sigilo: entro", 1, delegate { Partida p = P("rajoy", "vito", 4, 5); Game.Set(new Sigilo(p)); K(0x0D); }, delegate { return true; }); A("sigilo: empiezo", 3, delegate { K(0x0D); }, delegate { return ((Mini)Game.Cur).Phase == 1; });
            A("sigilo: mantener D mueve al personaje", 1, delegate { x0 = ((Sigilo)Game.Cur).X; PostMessage(h, 0x100, (IntPtr)0x44, (IntPtr)1); }, delegate { return ((Sigilo)Game.Cur).X > x0 + 40; }); A("sigilo: soltar D lo para", 1, delegate { PostMessage(h, 0x101, (IntPtr)0x44, unchecked((IntPtr)(int)0xC0000001)); x0 = -1; }, delegate { double x = ((Sigilo)Game.Cur).X; bool ok = x0 >= 0 && Math.Abs(x - x0) < 0.01; x0 = x; if (tries == 0 && !ok) { s[i] = Tuple.Create(s[i].Item1, 3, (Action)delegate { }, s[i].Item4); } return ok; });
#endif
            A("continúo la partida guardada", 1, delegate { Partida z = Partida.Cargar(1); guardado = z == null ? "" : z.Serialize(); Game.Set(new Novela(z)); }, delegate { return guardado.Length > 0 && C() == "Debate" && ((Mini)Game.Cur).p.elec[0] == 0; });
            if (GetSystemMetrics(78) > GetSystemMetrics(0)) { A("paso al segundo monitor", 1, delegate { SetWindowPos(h, IntPtr.Zero, GetSystemMetrics(76) + GetSystemMetrics(78) - 400, 60, 0, 0, 0x15); }, delegate { return true; }); A("se ajusta al segundo monitor", 1, delegate { v.Encaja(); }, delegate { GetWindowRect(h, rc); int[] mo = v.Monitor(); L("   ventana {0},{1}-{2},{3} zona útil {4},{5}-{6},{7}", rc[0], rc[1], rc[2], rc[3], mo[5], mo[6], mo[7], mo[8]); Foto(v, "ventana-monitor2"); return rc[0] >= mo[5] && rc[1] >= mo[6] && rc[2] <= mo[7] && rc[3] <= mo[8]; }); }
            if (corta) { int ini = s.FindIndex(q => q.Item1.StartsWith("continúo")); s.RemoveRange(0, ini); } v.Loaded += delegate { h = new System.Windows.Interop.WindowInteropHelper(v).Handle; }; bool hecho = false;
            app.DispatcherUnhandledException += delegate(object o, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) { bad++; L("EXCEPCIÓN " + e.Exception.ToString().Replace("{", "(").Replace("}", ")")); e.Handled = true; app.Shutdown(3); };
            v.Tras = delegate
            {
                double t = sw.Elapsed.TotalSeconds; if (t < sig + espera) return; espera = 0; if (i >= s.Count) { v.Close(); return; } Tuple<string, int, Action, Func<bool>> p = s[i];
                if (!hecho) { p.Item3(); hecho = true; sig = t + (p.Item2 > 5 ? 0.16 : 0.75); return; } bool ok = p.Item4(); hecho = false; if (ok) { L("bien: " + p.Item1); i++; tries = 0; } else if (++tries >= s[i].Item2) { L("ERROR: {0} (estoy en {1}, activa {2})", p.Item1, Game.Cur.Name, v.IsActive); bad++; i++; tries = 0; }
            };
            app.Run(v); if (Partida.Cargar(1) == null) { bad++; L("ERROR: al cerrar no queda partida guardada"); } L("Entrada: pasos {0}, errores {1}", s.Count, bad); return bad;
        }
        static void Foto(Window v, string n) { FrameworkElement l = (FrameworkElement)v.Content; double d = PresentationSource.FromVisual(v).CompositionTarget.TransformToDevice.M11; RenderTargetBitmap b = new RenderTargetBitmap((int)(l.ActualWidth * d), (int)(l.ActualHeight * d), 96 * d, 96 * d, PixelFormats.Pbgra32); b.Render(l); PngBitmapEncoder e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b)); using (FileStream f = File.Create(Path.Combine(dir, n + ".png"))) e.Save(f); }
        static int Icono(string file)
        {
            int[] sz = { 16, 24, 32, 48, 64, 128, 256 }; List<byte[]> im = new List<byte[]>();
            foreach (int s in sz) { string f = Path.Combine(dir, "ico" + s + ".png"); Save(f, s, s, delegate { D.Push(0, 0, s / 256.0, s / 256.0); D.Rect(6, 6, 244, 244, 56, "#e8457a", D.Ink, 12); D.Oval(80, 70, 50, 30, "#33ffffff"); D.Heart(128, 132, 10.6, "#fff4f8", D.Ink, 12); D.Path("M88,96 L128,74 L168,96 Z", "#e8457a", D.Ink, 7); foreach (int x in new[] { 98, 121, 144 }) D.Rect(x, 104, 14, 44, 3, "#e8457a", D.Ink, 5); D.Rect(86, 150, 84, 14, 3, "#e8457a", D.Ink, 6); D.Pop(); }); im.Add(File.ReadAllBytes(f)); }
            using (BinaryWriter w = new BinaryWriter(File.Create(file))) { w.Write((short)0); w.Write((short)1); w.Write((short)sz.Length); int off = 6 + 16 * sz.Length; for (int i = 0; i < sz.Length; i++) { w.Write((byte)(sz[i] == 256 ? 0 : sz[i])); w.Write((byte)(sz[i] == 256 ? 0 : sz[i])); w.Write((short)0); w.Write((short)1); w.Write((short)32); w.Write(im[i].Length); w.Write(off); off += im[i].Length; } foreach (byte[] b in im) w.Write(b); } return 0;
        }
    }
}
