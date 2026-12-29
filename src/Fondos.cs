using System;
using System.Collections.Generic;
using System.Globalization;

namespace Arrumacos
{
    public static class Fondos
    {
        const string K = D.Ink;
        static string S(string f, params object[] a) { return string.Format(CultureInfo.InvariantCulture, f, a); }
        static void F(string path, string fill, double w = 4) { D.Path(path, fill, K, w); }
        static void Glow(double x, double y, double r, string c, double a) { D.OvalB(x, y, r, r, D.Radial(D.A(c, a), D.A(c, 0))); }
        static void Candle(double x, double y, double s = 1) { D.Push(x, y, s, s); Glow(0, -22, 130, "#ffb84a", 0.5); D.Rect(-6, -14, 12, 30, 3, "#fff4dc", K, 3); D.Path("M0,-34 C8,-24 7,-15 0,-15 C-7,-15 -8,-24 0,-34 Z", "#ffcf4a", "#e8742a", 2.5); D.Rect(-13, 15, 26, 6, 3, "#e8b93a", K, 3); D.Pop(); }
        static void Column(double x, double y, double w, double h, string c, string d) { D.Rect(x, y, w, h, 0, c, K, 4); D.Rect(x + w * 0.62, y, w * 0.38, h, 0, d); for (int i = 1; i < 4; i++) D.Line(x + w * i / 4, y + 26, x + w * i / 4, y + h - 26, D.A(K, 0.25), 3); D.Rect(x - 9, y - 2, w + 18, 22, 4, "#e8c878", K, 4); D.Rect(x - 9, y + h - 22, w + 18, 24, 4, "#e8c878", K, 4); }
        static void Frame(double x, double y, double w, double h, string c, string motif) { D.Rect(x, y, w, h, 4, "#c9963a", K, 4); D.Rect(x + 9, y + 9, w - 18, h - 18, 2, c, K, 3); if (motif != null) { D.Push(x + w / 2, y + h / 2); D.Path(motif, "#33ffffff", D.A(K, 0.5), 3); D.Pop(); } }
        static void Noche(double a) { D.Rect(0, 0, 1280, 720, 0, D.A("#1a1240", a)); }

        public static void Draw(string n) { D.Rect(-40, -40, 1360, 800, 0, "#120a1a"); Cache.Draw("bg" + n, 0, 0, 1280, 720, delegate { Paint(n); }); }
        static void Paint(string n)
        {
            D.ClipRect(0, 0, 1280, 720);
            switch (n)
            {
                case "titulo": Titulo(); break;
                case "hemiciclo": Hemiciclo(0.28); break;
                case "apagon": Hemiciclo(0.72); break;
                case "salon": Salon(); break;
                case "cantina": Cantina(); break;
                case "pasillo": Pasillo(); break;
                case "armario": Armario(); break;
                case "despacho": Despacho(); break;
                case "generador": Generador(); break;
                case "amanecer": Amanecer(); break;
                case "arena": Arena(false); break;
                case "arenajefe": Arena(true); break;
                default: D.RectB(0, 0, 1280, 720, 0, D.Grad("#3a2458", "#1c1230")); break;
            }
            D.Pop();
        }
        static void Hemiciclo(double noche)
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#7a4a5c", "#4a2a44")); F("M160,-20 L1120,-20 C1080,70 200,70 160,-20 Z", "#cfe0f4"); for (int i = 0; i < 9; i++) D.Line(240 + i * 100, -10, 330 + i * 77, 50, K, 4); D.Rect(0, 60, 1280, 30, 0, "#e8c878", K, 4);
            for (int i = 0; i < 9; i++) { double x = 20 + i * 142; D.Rect(x + 26, 104, 92, 150, 40, "#5a3448", K, 4); D.Rect(x + 40, 118, 64, 134, 28, i == 4 ? "#a83a4a" : "#44283a"); D.Rect(x - 14, 92, 26, 200, 2, "#b98a72", K, 4); D.Rect(x - 18, 90, 34, 14, 3, "#e8c878", K, 3); }
            D.Rect(0, 252, 1280, 40, 0, "#8a5a52", K, 4); for (int i = 0; i < 64; i++) D.Rect(i * 20 + 5, 258, 8, 26, 4, "#d8b08a"); D.Rect(0, 288, 1280, 10, 0, "#e8c878", K, 3);
            for (int r = 0; r < 6; r++)
            {
                double y = 316 + r * 60 + r * r * 3, sz = 44 + r * 11; int m = 9 - (r > 3 ? 1 : 0); string c = D.Mix("#8a2f3e", "#d8455a", r / 6.0);
                for (int side = -1; side <= 1; side += 2) for (int j = 0; j < m; j++) { double x = 640 + side * (70 + r * 10 + j * (sz + 12)), yy = y - Math.Pow(j / 8.0, 2) * 46; D.Rect(x - sz / 2, yy, sz, sz * 1.05, 11, c, K, 3.5); D.Rect(x - sz / 2 + 7, yy + 7, sz - 14, sz * 0.4, 7, D.Mix(c, "#ffffff", 0.16)); D.Rect(x - sz / 2 - 5, yy + sz * 0.62, sz + 10, sz * 0.5, 4, "#7a4a34", K, 3.5); }
            }
            F("M596,298 L684,298 L780,720 L500,720 Z", "#b0405a"); D.Path("M604,298 L676,298 L758,720 L522,720 Z", "#c9506a"); Noche(noche);
            if (noche < 0.5) { D.Path("M420,0 L560,0 L760,720 L300,720 Z", "#14cfe0ff"); D.Path("M760,0 L860,0 L1140,720 L820,720 Z", "#10cfe0ff"); Candle(150, 300); Candle(1130, 300); Candle(400, 288, 0.8); Candle(880, 288, 0.8); } else { D.Path("M420,0 L560,0 L760,720 L300,720 Z", "#22cfe0ff"); foreach (int x in new[] { 180, 350, 930, 1100 }) { D.Oval(x, 200, 7, 9, "#fff6b0"); D.Oval(x + 24, 200, 7, 9, "#fff6b0"); D.Oval(x, 201, 2.5, 5, K); D.Oval(x + 24, 201, 2.5, 5, K); } }
        }
        static void Salon()
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#5a4a86", "#8a5a86")); for (int i = 0; i < 5; i++) { double x = 60 + i * 260; D.Path(S("M{0},440 L{0},170 C{0},70 {1},70 {1},170 L{1},440 Z", x, x + 150), "#26234e", K, 4.5); D.Path(S("M{0},440 L{0},180 C{0},90 {1},90 {1},180 L{1},440 Z", x + 14, x + 136), "#34407e"); D.Oval(x + 100, 160, 18, 18, "#f4f0d0"); D.Line(x + 75, 92, x + 75, 440, K, 4); D.Line(x + 6, 250, x + 144, 250, K, 4); for (int j = 0; j < 5; j++) D.Oval(x + 30 + (j * 37) % 90, 120 + (j * 53) % 110, 2, 2, "#ffffff"); }
            for (int i = 0; i < 5; i++) Column(-6 + i * 260 - 26 + 0, 40, 52, 410, "#e0c8b8", "#b89a98"); Column(1262, 40, 52, 410, "#e0c8b8", "#b89a98"); D.Rect(0, 0, 1280, 44, 0, "#e8c878", K, 4); for (int i = 0; i < 32; i++) D.Rect(i * 40 + 12, 12, 18, 22, 4, "#c9963a");
            D.RectB(0, 440, 1280, 280, 0, D.Grad("#8a5f94", "#4a3468")); D.Line(0, 440, 1280, 440, K, 5);
            string[] tc = { "#ff6f9c", "#ffd36b", "#6fe0d0", "#b07be0" }; for (int r = 0; r < 5; r++) for (int c = -6; c < 6; c++) { double y1 = 448 + r * r * 9 + r * 18, y2 = 448 + (r + 1) * (r + 1) * 9 + (r + 1) * 18, k1 = 70 + r * 26, k2 = 70 + (r + 1) * 26; D.Path(S("M{0},{1} L{2},{1} L{3},{4} L{5},{4} Z", 640 + c * k1, y1, 640 + (c + 1) * k1, 640 + (c + 1) * k2, y2, 640 + c * k2), D.A(tc[Math.Abs(r * 3 + c) % 4], 0.55), D.A(K, 0.7), 3); }
            foreach (int x in new[] { 320, 960 }) { D.Line(x, 0, x, 90, K, 6); F(S("M{0},90 C{1},150 {2},150 {3},90 Z", x - 90, x - 60, x + 60, x + 90), "#e8c878"); for (int i = -3; i <= 3; i++) { Glow(x + i * 28, 80, 60, "#ffe08a", 0.4); D.Rect(x + i * 28 - 4, 68, 8, 24, 3, "#fff4dc", K, 2.5); D.Oval(x + i * 28, 62, 4, 7, "#ffcf4a"); } }
            Noche(0.2);
        }
        static void Cantina()
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#6a4238", "#8a5a42")); for (int i = 0; i < 16; i++) for (int j = 0; j < 7; j++) D.Rect(i * 84 - (j % 2) * 42, j * 44, 80, 40, 3, D.A("#2a1410", 0.16 + ((i * 7 + j * 3) % 5) * 0.03));
            for (int s = 0; s < 2; s++) { double y = 150 + s * 120; D.Rect(170, y, 940, 16, 3, "#5a3020", K, 4); string[] bc = { "#4fae54", "#e8455a", "#e8b93a", "#6f9fe0", "#b07be0", "#d8784a" }; for (int i = 0; i < 20; i++) { double x = 196 + i * 46, h = 56 + (i * 13 + s * 7) % 26; string c = bc[(i * 5 + s * 2) % 6]; D.Rect(x, y - h, 24, h, 6, c, K, 3.5); D.Rect(x + 7, y - h - 18, 10, 22, 3, c, K, 3); D.Rect(x + 3, y - h * 0.62, 18, h * 0.32, 2, "#fff4dc"); D.Line(x + 6, y - h + 8, x + 6, y - 10, "#55ffffff", 3); } }
            D.Rect(28, 60, 124, 190, 6, "#2a3a34", K, 6); D.Out("TAPAS", 90, 68, 24, "#fff4dc", "#2a3a34", 1); string[] t = { "Bravas", "Consenso (no hay)", "Tortilla de moción", "Ensaladilla mixta", "Croqueta a pactar" }; for (int i = 0; i < 5; i++) D.Text(t[i], 36, 108 + i * 26, 11.5, "#dff0e4", 0, "Segoe Print");
            for (int i = 0; i < 4; i++) { D.Push(1160 + (i % 2) * 48, 0); D.Line(0, 0, 0, 60 + i * 20, K, 4); F("M-16,60 C-34,120 -26,190 0,196 C26,190 34,120 16,60 Z", "#a83a3a"); D.Line(-8, 90, -12, 160, "#66ffffff", 5); D.Pop(); }
            for (int i = 0; i < 4; i++) { double x = 250 + i * 260; D.Line(x, 0, x, 40, K, 4); F(S("M{0},76 C{0},34 {1},34 {1},76 Z", x - 44, x + 44), "#3f7a5a"); Glow(x, 90, 150, "#ffc04a", 0.4); D.Oval(x, 80, 13, 10, "#fff1b8", K, 3); }
            D.Rect(-10, 420, 1300, 40, 6, "#c98a4a", K, 5); D.Rect(-10, 426, 1300, 9, 0, "#e8b87a"); D.Rect(-10, 460, 1300, 270, 0, "#7a4a30", K, 5); for (int i = 0; i < 9; i++) D.Rect(20 + i * 144, 484, 118, 220, 8, "#8e5a3a", K, 4);
            for (int i = 0; i < 4; i++) { double x = 560 + i * 54; D.Rect(x - 6, 372, 12, 50, 3, "#d8dbe6", K, 3.5); D.Rect(x - 14, 340, 28, 34, 7, new[] { "#e8b93a", "#e8455a", "#6f9fe0", "#4fae54" }[i], K, 3.5); D.Rect(x - 5, 396, 22, 8, 3, "#d8dbe6", K, 3); } Noche(0.16);
        }
        static void Pasillo()
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#4a3a62", "#5a4468")); F("M0,0 L430,210 L430,470 L0,720 Z", "#6a4a68"); F("M1280,0 L850,210 L850,470 L1280,720 Z", "#5c4060"); F("M0,0 L1280,0 L850,210 L430,210 Z", "#8a6a80"); F("M0,720 L1280,720 L850,470 L430,470 Z", "#4a3050"); F("M260,720 L1020,720 L720,470 L560,470 Z", "#b0405a"); D.Path("M330,720 L950,720 L704,470 L576,470 Z", "#c9506a"); D.Rect(430, 210, 420, 260, 0, "#4a3860", K, 4.5);
            D.Rect(560, 270, 160, 200, 8, "#7a4a38", K, 4.5); D.Line(640, 270, 640, 470, K, 4); D.Oval(630, 376, 5, 5, "#e8b93a", K, 2.5); D.Oval(650, 376, 5, 5, "#e8b93a", K, 2.5); D.Rect(596, 232, 88, 26, 5, "#3fa66b", K, 3.5); D.Text("SALIDA", 640, 234, 17, "#ffffff", 1, D.Body, true);
            foreach (int s in new[] { 0, 1 }) { D.Push(s * 1280, 0, s == 0 ? 1 : -1, 1); F("M60,150 L180,196 L180,560 L60,622 Z", "#7a4a38"); D.Path("M80,190 L160,216 L160,340 L80,340 Z", "#8e5c46", K, 3); F("M230,190 L300,216 L300,330 L230,336 Z", "#c9963a"); D.Path("M240,206 L290,226 L290,320 L240,325 Z", "#3a4a72", K, 3); F("M340,232 L400,254 L400,484 L340,516 Z", "#7a4a38"); D.Pop(); }
            Candle(330, 250, 0.7); Candle(950, 250, 0.7); D.Rect(300, 262, 60, 8, 3, "#e8b93a", K, 3); D.Rect(920, 262, 60, 8, 3, "#e8b93a", K, 3); Noche(0.34);
        }
        static void Armario()
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#3a2a30", "#2a1c28")); for (int i = 0; i < 14; i++) D.Rect(i * 94, 0, 88, 720, 0, i % 2 == 0 ? "#4e362e" : "#5a3e34", D.A(K, 0.8), 4); D.Rect(0, 90, 1280, 20, 6, "#a87a3a", K, 4);
            string[] c = { "#5a6fa8", "#8a8a96", "#a84a5a", "#4f7a5a", "#e8d8b8", "#6a4a8a" }; for (int i = 0; i < 12; i++) { double x = 70 + i * 104; D.Path(S("M{0},112 C{0},92 {1},88 {1},76", x, x + 10), null, "#d8dbe6", 5); F(S("M{0},112 L{1},160 L{2},420 L{3},420 L{4},160 Z", x, x - 46, x - 40, x + 40, x + 46), c[(i * 5) % 6]); D.Line(x, 130, x, 400, D.A(K, 0.5), 3); }
            for (int i = 0; i < 9; i++) { D.Rect(40 + i * 140, 560 - (i * 31) % 50, 116, 70, 6, "#b98a5a", K, 4); D.Rect(86 + i * 140, 560 - (i * 31) % 50, 24, 70, 0, "#d8b080"); } D.Path("M600,0 L680,0 L760,720 L520,720 Z", "#22ffe9b8"); Glow(640, 330, 460, "#ff9a6a", 0.28); Noche(0.25);
        }
        static void Despacho()
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#4e5a72", "#6a6478")); for (int k = 0; k < 2; k++) { double x0 = k * 900; D.Rect(x0 + 20, 50, 340, 380, 6, "#6a4232", K, 5); for (int s = 0; s < 4; s++) { D.Rect(x0 + 32, 62 + s * 92, 316, 78, 2, "#3e2620"); for (int i = 0; i < 13; i++) { string[] c = { "#a84a4a", "#4a6a9a", "#c9a04a", "#5a8a5a", "#8a5a9a" }; double h = 48 + (i * 17 + s * 11) % 24; D.Rect(x0 + 38 + i * 24, 140 + s * 92 - h, 20, h, 2, c[(i * 3 + s + k) % 5], K, 2.5); } } }
            Frame(430, 60, 130, 170, "#5a3a4a", "M0,-50 C22,-50 26,-20 14,-6 C40,4 44,40 44,60 L-44,60 C-44,40 -40,4 -14,-6 C-26,-20 -22,-50 0,-50 Z"); Frame(720, 60, 130, 170, "#3a4a5a", "M-40,30 L0,-40 L40,30 Z"); D.Rect(588, 70, 104, 104, 52, "#f4ecd8", K, 6); D.Line(640, 122, 640, 88, K, 6); D.Line(640, 122, 662, 136, K, 5);
            D.RectB(0, 430, 1280, 290, 0, D.Grad("#5a4048", "#3a2838")); D.Line(0, 430, 1280, 430, K, 5); F("M330,390 L950,390 L1010,440 L270,440 Z", "#a86a42"); D.Rect(290, 440, 700, 120, 4, "#7a4a30", K, 5); D.Rect(330, 460, 160, 80, 4, "#8e5a3a", K, 4); D.Rect(790, 460, 160, 80, 4, "#8e5a3a", K, 4);
            for (int p = 0; p < 4; p++) for (int i = 0; i < 9 - p; i++) D.Rect(380 + p * 150 + (i * 7) % 9, 386 - i * 9, 90, 11, 2, i % 3 == 0 ? "#f4ecd8" : "#ffffff", K, 2.5); Candle(620, 372, 0.9); for (int i = 0; i < 14; i++) { D.Push((i * 211) % 1260, 580 + (i * 67) % 130, 1, 0.6, (i * 47) % 90); D.Rect(-24, -16, 48, 32, 2, "#f4ecd8", D.A(K, 0.7), 3); D.Line(-14, -6, 14, -6, "#a89ab0", 2.5); D.Line(-14, 3, 8, 3, "#a89ab0", 2.5); D.Pop(); } Noche(0.22);
        }
        static void Generador()
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#2a3a3e", "#1e2430")); for (int i = 0; i < 9; i++) D.Rect(i * 150 - 10, 0, 144, 460, 0, i % 2 == 0 ? "#33474a" : "#2e4044", D.A(K, 0.8), 4); D.Limb("M-20,90 L420,90 L420,200", 30, "#7a5a4a", 4); D.Limb("M1300,130 L880,130 L880,210", 30, "#7a5a4a", 4); D.Limb("M-20,40 L1300,40", 20, "#5a6a72", 4);
            D.Rect(400, 170, 480, 290, 26, "#4fae54", K, 6); D.Rect(420, 190, 440, 60, 14, "#6fce74"); D.Oval(520, 340, 74, 74, "#2a3a34", K, 6); D.Oval(520, 340, 54, 54, "#e8f4e0", K, 4); D.Line(520, 340, 486, 312, "#e8304a", 7); D.Text("CONSENSO", 520, 356, 15, K, 1, D.Body, true); D.Rect(640, 290, 200, 100, 10, "#1c2430", K, 5); D.Text("GENERADOR", 740, 300, 24, "#7cff8a", 1, "Consolas", true); D.Text("0 % CONSENSO", 740, 332, 19, "#ff7a6a", 1, "Consolas", true); D.Text("alt.: cariño", 740, 358, 17, "#ff9ac0", 1, "Consolas", true);
            D.RectB(0, 460, 1280, 260, 0, D.Grad("#3a4a50", "#222a34")); D.Line(0, 460, 1280, 460, K, 5); for (int i = -8; i < 9; i++) D.Line(640 + i * 90, 460, 640 + i * 240, 720, D.A(K, 0.5), 3); for (int j = 0; j < 4; j++) D.Line(0, 484 + j * j * 22 + j * 10, 1280, 484 + j * j * 22 + j * 10, D.A(K, 0.5), 3);
            foreach (int x in new[] { 130, 1150 }) { D.Rect(x - 44, 380, 88, 84, 8, "#c98a4a", K, 4.5); F(S("M{0},382 C{1},330 {2},300 {0},270 C{3},300 {4},330 {0},382 Z", x, x + 60, x + 46, x - 46, x - 60), "#4fae54"); D.Line(x, 380, x, 290, K, 3.5); } Glow(740, 340, 260, "#7cff8a", 0.22); Noche(0.15);
        }
        static void Amanecer()
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#ff9a7a", "#ffe0a0")); Glow(640, 330, 520, "#fff4c0", 0.9); D.Oval(640, 350, 96, 96, "#fff1b0"); foreach (int[] c in new[] { new[] { 180, 110 }, new[] { 1040, 90 }, new[] { 860, 180 }, new[] { 380, 200 } }) { D.Oval(c[0], c[1], 90, 22, "#b3ffffff"); D.Oval(c[0] - 30, c[1] - 16, 44, 24, "#b3ffffff"); D.Oval(c[0] + 26, c[1] - 12, 38, 20, "#b3ffffff"); }
            for (int i = 0; i < 26; i++) { double h = 60 + (i * 47) % 90; D.Rect(i * 52 - 10, 420 - h, 54, 300, 0, "#d8848a", "#b8646e", 3); for (int j = 0; j < 3; j++) D.Rect(i * 52 + 6, 432 - h + j * 26, 10, 14, 2, (i + j) % 3 == 0 ? "#fff1b0" : "#a85a66"); }
            F("M-10,440 L1290,440 L1290,730 L-10,730 Z", "#e8d4c4"); for (int i = 0; i < 6; i++) { D.Rect(-10, 440 + i * 46, 1300, 46, 0, i % 2 == 0 ? "#efdccc" : "#dcc2b4", K, 3.5); }
            foreach (int s in new[] { 0, 1 }) { D.Push(s == 0 ? 130 : 1150, 440, s == 0 ? 1 : -1, 1); D.Rect(-92, -40, 190, 100, 5, "#c9b0a4", K, 5); F("M-70,-42 C-80,-110 -30,-130 16,-124 C20,-170 66,-186 92,-160 C112,-140 100,-104 78,-96 L80,-42 L52,-42 L48,-84 L-20,-80 L-26,-42 Z", "#8a6a4a", 5); D.Oval(58, -138, 40, 38, "#6e5238", K, 5); D.Oval(64, -132, 25, 24, "#a8825a", K, 4); D.Oval(56, -138, 3.4, 4.5, K); D.Oval(74, -138, 3.4, 4.5, K); D.Path("M58,-122 Q66,-114 74,-122", null, K, 3.5); D.Oval(92, -54, 19, 19, "#c9963a", K, 4.5); D.Pop(); }
        }
        static void Titulo()
        {
            D.RectB(0, 0, 1280, 720, 0, D.Grad("#2a1c58", "#d8587a")); for (int i = 0; i < 60; i++) D.Oval((i * 197) % 1280, (i * 71) % 330, 1 + i % 3, 1 + i % 3, "#ccffffff"); D.Oval(1040, 130, 66, 66, "#fff1c8"); D.Oval(1016, 116, 56, 56, "#3a2766"); Glow(640, 520, 700, "#ff8a9a", 0.5);
            F("M330,330 L640,214 L950,330 Z", "#5a3a72", 5); F("M400,318 L640,230 L880,318 Z", "#6e4a86", 3.5); D.Heart(640, 284, 3, "#ff6f9c", K, 4); D.Rect(300, 330, 680, 34, 3, "#7a5490", K, 5); D.Rect(330, 364, 620, 250, 0, "#4a2e62", K, 5); for (int i = 0; i < 6; i++) { double x = 352 + i * 104; D.Rect(x, 366, 54, 246, 4, "#8a64a0", K, 4.5); D.Rect(x + 32, 366, 22, 246, 0, "#6e4a86"); } for (int i = 0; i < 5; i++) D.Rect(412 + i * 104, 440, 38, 174, 18, i == 2 ? "#ffcf6a" : "#2a1a40", K, 4);
            for (int i = 0; i < 4; i++) D.Rect(280 - i * 34, 612 + i * 28, 720 + i * 68, 32, 3, i % 2 == 0 ? "#6e4a86" : "#5a3a72", K, 4.5);
        }
        static void Arena(bool jefe)
        {
            if (!jefe)
            {
                D.Rect(0, 0, 1280, 720, 0, "#8a7a94"); for (int i = 0; i < 16; i++) for (int j = 0; j < 9; j++) D.Rect(i * 80, j * 80, 80, 80, 0, (i + j) % 2 == 0 ? "#96869e" : "#857590"); for (int i = 0; i < 26; i++) { D.Push((i * 263) % 1240 + 20, 90 + (i * 149) % 580, 1, 1, (i * 47) % 180); D.Rect(-17, -23, 34, 46, 2, "#c9bed0", "#6a5c78", 2.5); for (int k = 0; k < 4; k++) D.Line(-10, -13 + k * 8, 10 - k % 2 * 6, -13 + k * 8, "#9a8ca6", 2); D.Pop(); }
                D.Rect(0, 0, 1280, 46, 0, "#5a4258", K, 5); for (int i = 0; i < 8; i++) { D.Rect(30 + i * 160, 4, 100, 34, 3, "#7a5a48", K, 3.5); D.Rect(70 + i * 160, 12, 20, 8, 2, "#e8c878"); } D.Oval(640, 380, 170, 170, null, "#33ffffff", 8); D.Oval(640, 380, 150, 150, null, "#22ffffff", 4);
            }
            else
            {
                D.Rect(0, 0, 1280, 720, 0, "#3e5054"); for (int i = 0; i < 16; i++) for (int j = 0; j < 9; j++) D.Rect(i * 80 + 2, j * 80 + 2, 76, 76, 5, (i * 3 + j * 5) % 4 == 0 ? "#465c60" : "#41555a"); D.Oval(640, 380, 250, 250, "#4d6a5e", "#7cc48a", 7); D.Oval(640, 380, 214, 214, null, "#5a8a6e", 4);
                D.Push(640, 380); D.Path("M0,120 L0,-10 M0,30 C-70,30 -100,-20 -96,-80 C-30,-84 0,-40 0,30 M0,0 C50,-6 86,-44 82,-100 C30,-100 0,-60 0,0", "#5a8f6a", "#7cc48a", 7); D.Pop(); D.Rect(0, 0, 1280, 50, 0, "#26343a", K, 5); for (int i = 0; i < 20; i++) D.Path(S("M{0},36 L{1},36 L{2},50 L{3},50 Z", i * 66, i * 66 + 30, i * 66 + 14, i * 66 - 16), "#e8b93a");
                foreach (int[] c in new[] { new[] { 60, 110 }, new[] { 1220, 110 }, new[] { 60, 660 }, new[] { 1220, 660 } }) { D.Oval(c[0], c[1], 34, 34, "#b87a42", K, 4.5); D.Oval(c[0], c[1], 25, 25, "#4a3024"); for (int k = 0; k < 6; k++) { D.Push(c[0], c[1], 1, 1, k * 60); D.Path("M0,0 C-14,-16 -8,-38 0,-44 C8,-38 14,-16 0,0 Z", "#4fae54", K, 3); D.Pop(); } }
            }
            D.OvalB(640, 360, 980, 640, D.Radial("#00100818", "#77100818"));
        }
    }
}
