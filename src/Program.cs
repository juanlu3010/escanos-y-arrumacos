using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

[assembly: AssemblyTitle("Escaños y Arrumacos")]
[assembly: AssemblyDescription("Novela visual de parodia política. Todo es ficción.")]
[assembly: AssemblyProduct("Escaños y Arrumacos")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace Arrumacos
{
    public class Lienzo : FrameworkElement
    {
        readonly DrawingVisual v = new DrawingVisual(); public double S = 1, OX, OY;
        public Lienzo() { AddVisualChild(v); Focusable = true; }
        protected override int VisualChildrenCount { get { return 1; } }
        protected override Visual GetVisualChild(int i) { return v; }
        protected override HitTestResult HitTestCore(PointHitTestParameters p) { return new PointHitTestResult(this, p.HitPoint); }
        public void Render()
        {
            double w = Math.Max(1, ActualWidth), h = Math.Max(1, ActualHeight); S = Math.Min(w / 1280, h / 720); OX = (w - 1280 * S) / 2; OY = (h - 720 * S) / 2; PresentationSource src = PresentationSource.FromVisual(this); double dpi = src != null && src.CompositionTarget != null ? src.CompositionTarget.TransformToDevice.M11 : 1; Cache.SetScale(S * dpi);
            using (DrawingContext dc = v.RenderOpen()) { D.dc = dc; dc.DrawRectangle(Brushes.Black, null, new Rect(0, 0, w, h)); D.Push(OX, OY, S, S); D.ClipRect(0, 0, 1280, 720); Game.Draw(); D.Pop(); D.Pop(); }
        }
    }

    public class Ventana : Window
    {
        readonly Lienzo l = new Lienzo(); readonly Stopwatch sw = Stopwatch.StartNew(); double last; TimeSpan lastR; bool full; WindowState antes; Rect sitio; public int Frames; public double Peor; readonly List<double> dts = new List<double>();
        public List<double> Dts { get { return dts; } }
        public Ventana()
        {
            Title = "Escaños y Arrumacos"; Background = Brushes.Black; Content = l; WindowStartupLocation = WindowStartupLocation.CenterScreen; MinWidth = 640; MinHeight = 400; UseLayoutRounding = true; Rect wa = SystemParameters.WorkArea; double k = Math.Min(1.25, Math.Min((wa.Width - 60) / 1296, (wa.Height - 40) / 760)); Width = 1280 * k + 16; Height = 720 * k + 39;
            try { using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("icono.ico")) if (s != null) Icon = BitmapFrame.Create(s, BitmapCreateOptions.None, BitmapCacheOption.OnLoad); } catch (Exception) { }
            PreviewKeyDown += delegate(object o, KeyEventArgs e) { Key q = e.Key == Key.System ? e.SystemKey : e.Key; if (q == Key.F4 && (Keyboard.Modifiers & ModifierKeys.Alt) != 0) return; if (q == Key.Return && (Keyboard.Modifiers & ModifierKeys.Alt) != 0) { Alterna(); e.Handled = true; return; } if (!e.IsRepeat) In.KeyDown(q); e.Handled = true; }; PreviewKeyUp += delegate(object o, KeyEventArgs e) { In.KeyUp(e.Key == Key.System ? e.SystemKey : e.Key); e.Handled = true; };
            MouseMove += delegate(object o, MouseEventArgs e) { Punto(e.GetPosition(l)); In.MMoved = true; }; MouseDown += delegate(object o, MouseButtonEventArgs e) { Punto(e.GetPosition(l)); if (e.ChangedButton == MouseButton.Left) { In.MDown = In.MHit = true; In.MMoved = true; Mouse.Capture(l); } else if (e.ChangedButton == MouseButton.Right) In.RHit = true; }; MouseUp += delegate(object o, MouseButtonEventArgs e) { if (e.ChangedButton == MouseButton.Left) { In.MDown = false; Mouse.Capture(null); } };
            Deactivated += delegate { if (Game.Bot) return; In.Release(); Mini m = Game.Cur as Mini; if (m != null && m.Phase == 1 && !Game.Paused) { Game.Paused = true; UI.Reset(); Audio.Duck(true); } };
            Closing += delegate { Novela n = Game.Cur as Novela; if (n != null) n.p.Guardar(); Ajustes.Save(); Audio.Stop(); }; Loaded += delegate { Encaja(); if (Ajustes.Full) Alterna(); Activate(); l.Focus(); }; CompositionTarget.Rendering += Cuadro; Game.ToggleFull = delegate { pideAlterna = true; }; Game.IsFull = delegate { return full; }; Game.Quit = delegate { Dispatcher.BeginInvoke(new Action(Close)); };
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h, int f); [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, int[] i); [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr z, int x, int y, int w, int hh, int f);
        public int[] Monitor() { int[] i = new int[10]; i[0] = 40; GetMonitorInfo(MonitorFromWindow(new System.Windows.Interop.WindowInteropHelper(this).Handle, 2), i); return i; }
        // Ajusta la ventana al monitor en el que se abre, que puede no ser el principal
        public void Encaja()
        {
            int[] m = Monitor(); double d = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M11, aw = m[7] - m[5], ah = m[8] - m[6]; if (aw < 100 || ah < 100) return; double k = Math.Min(1.25, Math.Min((aw / d - 60) / 1296, (ah / d - 40) / 760)); int w = (int)((1280 * k + 16) * d), h = (int)((720 * k + 39) * d); SetWindowPos(new System.Windows.Interop.WindowInteropHelper(this).Handle, IntPtr.Zero, m[5] + ((int)aw - w) / 2, m[6] + ((int)ah - h) / 2, w, h, 0x14);
        }
        void Punto(Point p) { In.M = new Point((p.X - l.OX) / l.S, (p.Y - l.OY) / l.S); }
        void Alterna()
        {
            full = !full; Ajustes.Full = full; if (full) { antes = WindowState; WindowState = WindowState.Normal; sitio = new Rect(Left, Top, Width, Height); WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.NoResize; WindowState = WindowState.Maximized; } else { WindowState = WindowState.Normal; WindowStyle = WindowStyle.SingleBorderWindow; ResizeMode = ResizeMode.CanResize; Left = sitio.Left; Top = sitio.Top; Width = sitio.Width; Height = sitio.Height; WindowState = antes; } Ajustes.Save();
        }
        public Action Tras = null; public int Vel = 1; bool pideAlterna, dentro;
        void Cuadro(object o, EventArgs e)
        {
            // Cambiar el tamaño de la ventana puede volver a llamar aquí: nunca se hace a mitad de un dibujo.
            RenderingEventArgs r = (RenderingEventArgs)e; if (dentro || r.RenderingTime == lastR) return; if (pideAlterna) { pideAlterna = false; dentro = true; try { Alterna(); } finally { dentro = false; } } lastR = r.RenderingTime; double now = sw.Elapsed.TotalSeconds, dt = now - last; last = now; Frames++; dts.Add(dt); if (dts.Count > 20000) dts.RemoveRange(0, 10000); dt = Math.Min(0.05, dt);
            for (int i = 1; i < Vel; i++) { Game.Update(1 / 60.0); In.EndFrame(); } Game.Update(dt); l.Render(); Mini m = Game.Cur as Mini; Cursor c = m != null && m.HideCursor && !Game.Paused ? Cursors.None : Cursors.Arrow; if (Cursor != c) Cursor = c; In.EndFrame(); if (Tras != null) Tras();
        }
    }

    public static class Programa
    {
        [STAThread]
        public static int Main(string[] a)
        {
            Ajustes.Load(); Audio.Apply();
            if (a.Length > 0 && a[0].StartsWith("--")) return Pruebas.Run(a);
            bool unico; using (Mutex mx = new Mutex(true, "EscanosYArrumacos.Unico", out unico))
            {
                if (!unico) { MessageBox.Show("El juego ya está abierto.", "Escaños y Arrumacos"); return 0; }
                AppDomain.CurrentDomain.UnhandledException += delegate(object o, UnhandledExceptionEventArgs e) { Ajustes.Write("error.txt", DateTime.Now + "\n" + e.ExceptionObject); };
                Audio.Start(); Application app = new Application(); Ventana v = new Ventana(); Game.Set(new Aviso()); app.Run(v); return 0;
            }
        }
    }
}
