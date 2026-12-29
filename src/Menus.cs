using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace Arrumacos
{
    public class Aviso : Scene
    {
        double t;
        public override void Enter() { Audio.Music("titulo"); }
        public override void Update(double dt) { t += dt; }
        public override void Draw()
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#2a1c44", "#1a1028")); UI.Panel(170, 70, 940, 580); D.Out("AVISO IMPORTANTE", 640, 92, 46, "#ffd36b", D.Ink, 5); D.Heart(330, 128, 2.2, "#ff6f9c", D.Ink, 4, -12); D.Heart(950, 128, 2.2, "#ff6f9c", D.Ink, 4, 12);
            string[] s = { "Esto es una parodia. Una obra de ficción absurda y humorística.", "Todos los diálogos, situaciones y romances son inventados. Ninguna persona real ha dicho ni hecho nada de lo que aparece aquí, ni ha participado en el juego ni lo respalda.", "Los personajes son caricaturas animales, todas adultas. El humor reparte por igual a todos los partidos: si crees que tu favorito sale peor parado, espera dos frases.", "No pretende informar, ofender ni pedir el voto. Como mucho, un beso de dibujos animados." };
            double y = 172; for (int i = 0; i < s.Length; i++) y += D.Text(s[i], 230, y, i == 0 ? 27 : 24, i == 0 ? "#ffffff" : "#eadff4", 1, D.Body, i == 0, 820) + 26;
            if (t > 0.6 && (UI.Button("Entendido, que empiece el pleno", 430, 566, 420, 60, "#e8457a", 24) || In.Hit(Key.Enter, Key.Space))) { In.Eat(); Game.Go(new Titulo()); }
        }
        public override void Bot(double dt) { if (t > 1) Game.Go(new Titulo()); }
    }

    public class Titulo : Scene
    {
        double t; bool hay;
        public override void Enter() { Audio.Music("titulo"); hay = Enumerable.Range(1, Partida.Slots).Any(i => Partida.Cargar(i) != null); }
        public override void Update(double dt) { t += dt; }
        public override void Draw()
        {
            Fondos.Draw("titulo"); for (int i = 0; i < 18; i++) { double k = (t * 0.06 + i * 0.173) % 1; D.Heart((i * 211) % 1280 + Math.Sin(t + i) * 20, 740 - k * 800, 1 + i % 3 * 0.6, D.A("#ff9ab8", Math.Sin(k * 3.14) * 0.6), null, 0, Math.Sin(t * 2 + i) * 15); }
            List<Personaje> l = Elenco.Todos.Where(p => Textos.Tiene(p.id)).ToList(); int g = (int)(t / 4) % Math.Max(1, l.Count); Personaje a = l[g], b = l[(g + 1 + g / 3) % l.Count]; if (a == b) b = l[(g + 1) % l.Count]; double f = t % 4, al = Math.Min(1, Math.Min(f * 3, (4 - f) * 3));
            D.Alpha(al); D.Push(170, 800, 1, 1 + Math.Sin(t * 2) * 0.004); Art.DrawFigure(a, 'c', 0, 0, -770, 0.95); D.Pop(); D.Push(1110, 800, 1, 1 + Math.Cos(t * 2) * 0.004); Art.DrawFigure(b, 's', 0, 0, -770, 0.95); D.Pop(); D.Pop();
            D.Push(640, 30 + Math.Sin(t * 1.6) * 4, 1, 1, -2); D.Out("ESCAÑOS", 0, 0, 92, "#ffffff", D.Ink, 9); D.Out("Y ARRUMACOS", 0, 88, 76, "#ff7fa6", D.Ink, 9); D.Pop(); D.Rect(452, 218, 376, 34, 15, "#e82b1c3d", D.Ink, 3); D.Text("Una parodia a oscuras en el Congreso", 640, 224, 18, "#ffe9b8", 1, D.Body, true);
            double y = 288, h = 58; if (hay) { if (UI.Button("Continuar", 490, y, 300, h, "#3fa66b", 26)) Game.Go(new Ranuras(false)); y += 72; }
            if (UI.Button("Nueva partida", 490, y, 300, h, "#e8457a", 26)) Game.Go(new Ranuras(true)); y += 72; if (UI.Button("Galería de finales", 490, y, 300, h, "#7a4a8c", 24)) Game.Go(new Galeria()); y += 72; if (UI.Button("Opciones", 490, y, 300, h, "#5a6fd6", 24)) Game.Go(new Opciones()); y += 72; if (UI.Button("Salir", 490, y, 300, h, "#6a5a78", 24)) Game.Quit();
            D.Text("Parodia. Todo es inventado.", 640, 692, 15, "#ccffffff", 1, D.Body);
        }
    }

    public class Opciones : Scene
    {
        public override void Draw()
        {
            Fondos.Draw("titulo"); D.Dim(0.4); UI.Panel(350, 90, 580, 540); D.Out("OPCIONES", 640, 108, 46, "#ffd36b", D.Ink, 5); Ajustes.Music = UI.Slider("m", "Música", Ajustes.Music, 420, 236, 440); Ajustes.Sfx = UI.Slider("s", "Sonidos", Ajustes.Sfx, 420, 316, 440); Audio.Apply();
            if (UI.Button(Game.IsFull() ? "Pantalla completa: sí" : "Pantalla completa: no", 420, 366, 440, 58, "#5a6fd6")) Game.ToggleFull(); D.Text("F11 cambia la pantalla completa en cualquier momento.\nEn la historia: clic o espacio para avanzar, Ctrl para ir rápido y Esc para el menú.", 420, 442, 17, "#eadff4", 1, D.Body, false, 440);
            if (UI.Button("Volver", 520, 548, 240, 56, "#e8457a") || In.Hit(Key.Escape)) { Ajustes.Save(); Game.Go(new Titulo()); }
        }
    }

    public class Ranuras : Scene
    {
        readonly bool nueva; Partida[] ps; int confirma, borra;
        public Ranuras(bool nueva) { this.nueva = nueva; }
        public override void Enter() { ps = Enumerable.Range(1, Partida.Slots).Select(i => Partida.Cargar(i)).ToArray(); }
        static string Donde(Partida p) { if (p.final >= 0) return Novela.FinNombre[p.final]; foreach (string l in Textos.Trama["cap" + p.cap]) if (l.StartsWith("@carta ")) return l.Substring(7).Replace("|", ": "); return "Capítulo " + p.cap; }
        public override void Draw()
        {
            Fondos.Draw("titulo"); D.Dim(0.5); D.Out(nueva ? "¿DÓNDE GUARDAMOS LA PARTIDA?" : "CONTINUAR PARTIDA", 640, 28, 44, "#ffd36b", D.Ink, 5); D.Text("El juego se guarda solo en cada línea.", 640, 88, 19, "#eadff4", 1, D.Body); bool modal = confirma > 0 || borra > 0;
            for (int i = 0; i < Partida.Slots; i++)
            {
                double x = 70 + (i % 2) * 580, y = 126 + (i / 2) * 168; Partida p = ps[i]; bool hot = false, en = !modal && (nueva || p != null); bool go = UI.Zone(x, y, p != null ? 490 : 560, 150, out hot, en); D.Rect(x, y + 6, 560, 150, 22, "#66000000"); D.Rect(x, y, 560, 150, 22, hot ? "#4a3264" : "#e82b1c3d", hot ? "#ffd36b" : D.Ink, 5);
                if (p == null) D.Text(nueva ? "Partida " + (i + 1) + ": libre" : "Partida " + (i + 1) + ": vacía", x + 280, y + 58, 26, nueva ? "#ffffff" : "#8a7a9c", 1, D.Body, true);
                else
                {
                    Art.DrawHead(p.Yo, 'n', 0, x + 74, y + 84, 0.62); Art.DrawHead(p.Tu, 's', 0, x + 186, y + 84, 0.62); D.Heart(x + 130, y + 122, 1.5, "#ff6f9c", D.Ink, 3); D.Text(Textos.E(p.Yo.corto + " y " + p.Tu.corto), x + 262, y + 18, 23, "#ffffff", 0, D.Body, true, 280); D.Text(Donde(p), x + 262, y + 47, 16, "#ffe9b8", 0, D.Body, false, 280); Novela.Corazones(x + 272, y + 103, p.cor, 0.95); D.Text(p.fecha, x + 262, y + 118, 14, "#b8a8cc", 0, D.Body);
                    if (UI.Button("X", x + 504, y + 98, 40, 38, "#a83a4a", 18, !modal)) borra = i + 1;
                }
                if (go) { if (!nueva) { p.Guardar(); Game.Go(new Novela(p)); } else if (p != null) confirma = i + 1; else Game.Go(new Eleccion(i + 1)); }
            }
            if (!modal && (UI.Button("Volver", 520, 646, 240, 54, "#6a5a78") || In.Hit(Key.Escape))) Game.Go(new Titulo());
            if (modal)
            {
                D.Dim(0.6); UI.Panel(360, 240, 560, 230); int s = confirma > 0 ? confirma : borra; D.Text(confirma > 0 ? "¿Empezar de cero en la partida " + s + "? La anterior se perderá." : "¿Borrar la partida " + s + "? No se puede recuperar. Los finales de la galería se conservan.", 390, 268, 23, "#ffffff", 1, D.Body, true, 500);
                if (UI.Button(confirma > 0 ? "Sí, empezar" : "Sí, borrar", 400, 390, 220, 54, "#c8434a")) { if (confirma > 0) Game.Go(new Eleccion(s)); else { Ajustes.Delete("partida" + s + ".txt"); Enter(); } confirma = borra = 0; }
                else if (UI.Button("Cancelar", 660, 390, 220, 54, "#5a6fd6") || In.Hit(Key.Escape)) confirma = borra = 0;
            }
        }
    }

    public class Eleccion : Scene
    {
        readonly int slot; string yo, ver; double t, cambio;
        public Eleccion(int slot) { this.slot = slot; ver = Elenco.Todos.First(p => Textos.Tiene(p.id)).id; }
        public override void Enter() { Audio.Music("comedia"); }
        public override void Update(double dt) { t += dt; cambio += dt; }
        public override void Draw()
        {
            Fondos.Draw("salon"); D.Dim(0.42); D.Out(yo == null ? "¿CON QUIÉN JUEGAS?" : "¿A QUIÉN QUIERES ENAMORAR?", 430, 20, 42, yo == null ? "#ffd36b" : "#ff8fb4", D.Ink, 5); string nv = ver;
            for (int i = 0; i < Elenco.Todos.Count; i++)
            {
                Personaje p = Elenco.Todos[i]; double x = 36 + (i % 4) * 200, y = 96 + (i / 4) * 178; bool ok = Textos.Tiene(p.id) && p.id != yo, hot; bool go = UI.Zone(x, y, 186, 164, out hot, ok); D.Rect(x, y + 5, 186, 164, 20, "#66000000"); D.Rect(x, y, 186, 164, 20, ok ? D.Mix(p.color, "#2b1c3d", hot ? 0.25 : 0.6) : "#3a3044", hot ? "#ffffff" : D.Ink, 5); D.ClipRect(x + 4, y + 4, 178, 156);
                if (!ok) D.Alpha(0.35); Art.DrawHead(p, hot ? (yo == null ? 'c' : 's') : 'n', 0, x + 93, y + 82, 0.62); if (!ok) D.Pop(); D.Pop(); D.Rect(x + 8, y + 128, 170, 29, 11, "#cc1c1228"); D.Text(p.id == yo ? "Eres tú" : Textos.Tiene(p.id) ? p.corto : "Próximamente", x + 93, y + 131, 18, ok ? "#ffffff" : "#a89ab8", 1, D.Body, true); if (hot) nv = p.id;
                if (go) { if (yo == null) { yo = p.id; if (ver == yo) nv = Elenco.Todos.First(q => Textos.Tiene(q.id) && q.id != yo).id; UI.Reset(); } else { Partida z = new Partida(); z.slot = slot; z.yo = yo; z.tu = p.id; z.cap = Guion.Caps[0]; z.Guardar(); Game.Go(new Novela(z)); } }
            }
            D.Rect(36 + 3 * 200, 96 + 2 * 178, 186, 164, 20, "#aa1c1228", D.Ink, 5); D.Text(yo == null ? "Paso 1 de 2" : "Juegas con", 36 + 693, 96 + 368, 18, "#ffe9b8", 1, D.Body, true); if (yo != null) Art.DrawHead(Elenco.Get(yo), 'c', 0, 36 + 693, 96 + 452, 0.5); else D.Heart(36 + 693, 96 + 446, 4 + Math.Sin(t * 4) * 0.4, "#ff6f9c", D.Ink, 5);
            if (nv != ver) { ver = nv; cambio = 0; }
            Personaje v = Elenco.Get(ver); double k = 1 - Math.Pow(1 - Math.Min(1, cambio * 4), 3); D.Rect(848, 20, 404, 680, 26, "#e82b1c3d", v.color, 5); D.ClipRect(852, 24, 396, 672); D.OvalB(1050, 330, 260, 330, D.Radial(D.A(v.color, 0.55), D.A(v.color, 0))); Art.DrawFigure(v, yo == null ? 'c' : 's', (int)(t * 1.0) % 4 == 3 && t % 1 < 0.13 ? 1 : 0, 1050 + (1 - k) * 60, 30, 0.655); D.Pop();
            D.Rect(860, 508, 380, 180, 18, "#ee1c1228"); D.Text(v.nombre, 1050, 514, 26, "#ffffff", 1, D.Body, true); D.Text(v.especie + "  ·  " + (v.ella ? "Tomboy" : "Femboy"), 1050, 546, 17, v.color, 1, D.Body, true); double h = D.Text(v.estilo, 876, 570, 17, "#eadff4", 1, D.Body, false, 348); D.Text(v.lema, 876, 574 + h, 18, "#ffe9b8", 1, D.Body, true, 348, true); D.Text("Ataque: " + v.ataque, 1050, 660, 16, "#b8a8cc", 1, D.Body, true);
            if (UI.Button(yo == null ? "Volver" : "Cambiar personaje", 36, 638, 260, 54, "#6a5a78") || In.Hit(Key.Escape)) { In.Eat(); if (yo == null) Game.Go(new Ranuras(true)); else { yo = null; UI.Reset(); } }
        }
    }

    public class Galeria : Scene
    {
        public override void Enter() { Audio.Music("romance"); }
        public override void Draw()
        {
            Fondos.Draw("salon"); D.Dim(0.62); D.Out("GALERÍA DE FINALES", 640, 12, 40, "#ffd36b", D.Ink, 5); int n = Elenco.Todos.Count, tot = Ajustes.Finales.Count; D.Text(tot + " de " + n * (n - 1) * 3 + " finales. Pulsa uno para volver a verlo.", 640, 66, 18, "#eadff4", 1, D.Body); double x0 = 210, y0 = 142, w = 92, h = 46; D.Text("Juegas con ↓   /   Enamoras a →", 26, 108, 13, "#b8a8cc", 0, D.Body, true); string info = null;
            for (int i = 0; i < n; i++) { Personaje c = Elenco.Todos[i]; Art.DrawHead(c, 'n', 0, x0 + i * w + w / 2, 116, 0.22); D.Rect(26, y0 + i * h, 178, h - 5, 10, D.A(D.Mix(c.color, "#2b1c3d", 0.45), 0.9)); Art.DrawHead(c, 'n', 0, 52, y0 + i * h + 22, 0.18); D.Text(c.corto, 78, y0 + i * h + 9, 17, "#ffffff", 0, D.Body, true); }
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++)
                {
                    double x = x0 + j * w, y = y0 + i * h; if (i == j) { D.Rect(x + 2, y, w - 4, h - 5, 9, "#44000000"); continue; } D.Rect(x + 2, y, w - 4, h - 5, 9, "#cc3b2a4a");
                    for (int f = 0; f < 3; f++) { bool ok = Ajustes.Has(Elenco.Todos[i].id, Elenco.Todos[j].id, f), hot = false; double cx = x + 18 + f * 28, cy = y + 20; bool go = ok && UI.Zone(cx - 14, y, 28, h - 5, out hot); D.Push(cx, cy, hot ? 1.25 : 1, hot ? 1.25 : 1); Icono(f, ok); D.Pop(); if (hot) info = Textos.E(Elenco.Todos[i].corto + " y " + Elenco.Todos[j].corto + ": " + Novela.FinNombre[f]); if (go) { Partida p = new Partida(); p.yo = Elenco.Todos[i].id; p.tu = Elenco.Todos[j].id; p.replay = true; p.final = f; p.cap = 6; Game.Go(new Novela(p)); } }
                }
            for (int f = 0; f < 3; f++) { D.Push(50 + f * 250, 676); Icono(f, true); D.Pop(); D.Text(Novela.FinNombre[f], 70 + f * 250, 666, 17, "#eadff4", 0, D.Body); } if (info != null) D.Text(info, 1010, 666, 17, "#ffd36b", 2, D.Body, true); if (UI.Button("Volver", 1030, 654, 220, 50, "#e8457a") || In.Hit(Key.Escape)) Game.Go(new Titulo());
        }
        static void Icono(int f, bool ok)
        {
            string l = ok ? D.Ink : "#2a1c38", o = "#54436a"; if (f == 0) D.Heart(0, 0, 1.05, ok ? "#ff5f8f" : o, l, 2.5); else if (f == 1) { D.Path("M-9,-8 L5,-8 L4,9 L-8,9 Z M5,-4 C14,-4 12,6 4,5", ok ? "#6fe0a0" : o, l, 2.5); } else { D.Oval(0, 2, 10, 8, ok ? "#ee8a2e" : o, l, 2.5); D.Line(0, -6, 3, -11, ok ? "#4f8a3f" : o, 3.5); }
        }
    }
}
