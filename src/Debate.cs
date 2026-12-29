using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace Arrumacos
{
    public class Debate : Mini
    {
        public const int Rondas = 6, Necesarias = 4; public const double Tiempo = 10;
        List<string[]> banco; List<Personaje> rivales; int ronda, ok, elegida; int[] orden; double t, fin; bool bien; readonly List<bool> marcas = new List<bool>(); double botT;
        public Debate(Partida p) { this.p = p; }
        public override string Titulo { get { return "El debate de la linterna"; } }
        public override string Musica { get { return "debate"; } }
        public override string[] Ayuda { get { return new[] { "Te lanzan una pulla. Elige la réplica que le da la vuelta.", "Las otras dos no vienen a cuento. O vienen de Cuenca.", "Tienes " + (int)Tiempo + " segundos por ronda. Acierta " + Necesarias + " de " + Rondas + ".", "Ratón o teclas 1, 2 y 3." }; } }
        protected override string GanarTexto { get { return ok + " réplicas de " + Rondas + ". La linterna es tuya y " + p.Tu.corto + " finge que no te mira."; } }
        protected override string PerderTexto { get { return "Has acertado " + ok + " de " + Rondas + ". Hacían falta " + Necesarias + "."; } }
        protected override void Reset()
        {
            banco = Textos.Debate.OrderBy(x => Game.R.Next()).Take(Rondas).ToList(); rivales = Elenco.Todos.Where(c => c.id != p.yo && Textos.Tiene(c.id)).OrderBy(x => Game.R.Next()).ToList(); ronda = ok = 0; marcas.Clear(); Prepara();
        }
        void Prepara() { orden = new[] { 1, 2, 3 }.OrderBy(x => Game.R.Next()).ToArray(); t = Tiempo; fin = 0; elegida = -1; botT = 0; }
        void Responde(int i) { if (fin > 0) return; elegida = i; bien = i >= 0 && orden[i] == 1; if (bien) ok++; marcas.Add(bien); fin = 1.7; Audio.Play(bien ? "acierto" : "error"); In.Eat(); }
        protected override void Tick(double dt)
        {
            if (fin > 0) { fin -= dt; if (fin <= 0) { ronda++; if (ronda >= Rondas) End(ok >= Necesarias); else Prepara(); } return; }
            int s0 = (int)Math.Ceiling(t); t -= dt; if (t < 4 && (int)Math.Ceiling(t) != s0) Audio.Play("tic"); if (t <= 0) { t = 0; Responde(-1); return; }
            for (int i = 0; i < 3; i++) if (In.Hit((Key)((int)Key.D1 + i), (Key)((int)Key.NumPad1 + i))) { Responde(i); return; }
        }
        protected override void DrawGame()
        {
            Fondos.Draw("hemiciclo"); int r = Math.Min(ronda, Rondas - 1); Personaje riv = rivales[r % rivales.Count]; char eR = fin <= 0 ? 'e' : bien ? 's' : 'c', eY = fin <= 0 ? 'n' : bien ? 'c' : 't';
            Art.DrawFigure(p.Yo, eY, 0, 170, 60, 0.98); Art.DrawFigure(riv, eR, fin <= 0 && t > Tiempo - 1.6 && (int)(t * 9) % 2 == 0 ? 2 : 0, 1110, 60, 0.98); string[] q = banco[r];
            D.Rect(340, 96, 600, 150, 26, "#66000000"); D.Rect(340, 90, 600, 150, 26, "#fffaf0", D.Ink, 5); D.Path("M925,150 L990,186 L925,196 Z", "#fffaf0", D.Ink, 5); D.Rect(900, 146, 34, 56, 0, "#fffaf0"); D.Text(riv.corto + " te suelta:", 370, 102, 18, D.Mix(riv.color, "#2a1b33", 0.35), 0, D.Body, true); D.Text(phase == 0 ? "…" : q[0], 370, 132, 28, "#2a1b33", 1, D.Body, true, 540);
            double k = t / Tiempo; D.Rect(340, 256, 600, 20, 9, "#3b2a4a", D.Ink, 4); D.Rect(343, 259, 594 * k, 14, 6, k < 0.35 ? "#ff5a5a" : "#ffd36b"); for (int i = 0; i < Rondas; i++) { D.Oval(536 + i * 42, 54, 15, 15, i < marcas.Count ? (marcas[i] ? "#4fc878" : "#e8455a") : "#4a3a5c", D.Ink, 4); if (i < marcas.Count) D.Path(marcas[i] ? S(530 + i * 42, 54) : X(536 + i * 42, 54), null, "#ffffff", 4); }
            for (int i = 0; i < 3; i++)
            {
                double y = 300 + i * 88; bool hot = false; bool go = phase == 1 && fin <= 0 && UI.Zone(330, y, 620, 76, out hot); string c = "#f7fffaf0"; if (fin > 0) c = orden[i] == 1 ? "#a8f0b8" : i == elegida ? "#ffb0b8" : "#c8bcd0"; else if (hot) c = "#ffffff";
                D.Rect(330, y + 5, 620, 76, 18, "#66000000"); D.Rect(330, y, 620, 76, 18, c, hot ? "#ff6f9c" : D.Ink, 5); D.Oval(366, y + 38, 19, 19, "#e8457a", D.Ink, 4); D.Text((i + 1).ToString(), 366, y + 25, 21, "#ffffff", 1, D.Body, true);
                System.Windows.Media.FormattedText f = D.Make(q[orden[i]], 20, "#2a1b33", D.Body, false, 530); D.dc.DrawText(f, new System.Windows.Point(400, y + 38 - f.Height / 2)); if (go) Responde(i);
            }
            if (fin > 0) D.Out(bien ? "¡ZASCA!" : elegida < 0 ? "¡TIEMPO!" : "Eso no venía a cuento…", 640, 580, bien ? 72 : 44, bien ? "#ffd36b" : "#ff9aa8", D.Ink, 7);
        }
        static string S(double x, double y) { return string.Format(System.Globalization.CultureInfo.InvariantCulture, "M{0},{1} L{2},{3} L{4},{5}", x - 1, y, x + 4, y + 6, x + 13, y - 6); }
        static string X(double x, double y) { return string.Format(System.Globalization.CultureInfo.InvariantCulture, "M{0},{1} L{2},{3} M{2},{1} L{0},{3}", x - 5, y - 5, x + 5, y + 5); }
        protected override void Play(double dt) { botT += dt; if (fin <= 0 && botT > 0.4) Responde(Array.IndexOf(orden, 1)); }
    }
}
