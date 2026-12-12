using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace SaksiApp
{
    // ================================================================ Windows API
    static class Native
    {
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder sb, int n);
        public delegate IntPtr HookProc(int code, IntPtr w, IntPtr l);
        [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr SetWindowsHookEx(int id, HookProc fn, IntPtr mod, uint tid);
        [DllImport("user32.dll")] public static extern IntPtr CallNextHookEx(IntPtr h, int code, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] public static extern bool UnhookWindowsHookEx(IntPtr h);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandle(string name);
        [DllImport("user32.dll")] public static extern bool GetLastInputInfo(ref LASTINPUTINFO li);
        [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
        [StructLayout(LayoutKind.Sequential)] public struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }
        public static string ClassOf(IntPtr h) { StringBuilder sb = new StringBuilder(256); GetClassName(h, sb, 256); return sb.ToString(); }
        public static double IdleSeconds()
        {
            LASTINPUTINFO li = new LASTINPUTINFO(); li.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            if (!GetLastInputInfo(ref li)) return 0;
            return ((uint)Environment.TickCount - li.dwTime) / 1000.0;
        }
    }

    // ================================================================ türler
    class Species
    {
        public string Key, Name, Desc, FlowerWord; public double TotalH, Decay, WaterAdd, OverPause;
        public string[] Talk;
        public static readonly Species[] All = {
            new Species { Key = "sardunya", Name = "Sardunya", Desc = "Anneannenin sardunyasından bir dal. Orta düzeyde su ister, kırmızı çiçek açar.", FlowerWord = "çiçek",
                TotalH = 120, Decay = 2.0, WaterAdd = 45, OverPause = 3,
                Talk = new[] { "Yapraklarım güneşe döndü bile.", "Anneanne de böyle konuşurdu bana.", "Bir gün balkona çıkarsın beni, değil mi?", "Çiçeklerim kırmızı olacak." } },
            new Species { Key = "feslegen", Name = "Fesleğen", Desc = "Hızlı büyür ama çok su içer. Kokusu odaya yayılır.", FlowerWord = "fesleğen dalı",
                TotalH = 80, Decay = 3.2, WaterAdd = 50, OverPause = 3,
                Talk = new[] { "Mmm, bugün güzel kokuyorum.", "Domatesle çok iyi anlaşırım.", "Sulamayı unutma, çabuk susarım.", "Beni koklamak serbest." } },
            new Species { Key = "kaktus", Name = "Kaktüs", Desc = "Yavaş büyür, çok az su ister. Fazla sulanırsa küser.", FlowerWord = "kaktüs çiçeği",
                TotalH = 170, Decay = 0.6, WaterAdd = 30, OverPause = 8,
                Talk = new[] { "Ben iyiyim, sağ ol. Su istemiyorum.", "Dikenlerim sadece görüntü.", "Sabırlı olan çiçek açar.", "Çöl rüyası gördüm." } },
            new Species { Key = "monstera", Name = "Deve tabanı", Desc = "Büyük yapraklar çıkarır; olgunlaşınca yaprakları delik delik olur.", FlowerWord = "yaprak çeliği",
                TotalH = 150, Decay = 1.8, WaterAdd = 45, OverPause = 3,
                Talk = new[] { "Yeni bir yaprak geliyor, hissediyorum.", "Biraz daha yer açar mısın?", "Kadıköy'deki akrabam tavana değmiş.", "Yapraklarımı tozdan sil bazen." } }
        };
        public static Species Get(string k) { foreach (Species s in All) if (s.Key == k) return s; return All[0]; }
    }

    // ================================================================ çizim
    class Cv
    {
        public const int W = 40, H = 58, CX = 20, SOIL = 46;
        public Bitmap B; Random rnd; public double[] R = new double[12];
        public Cv(int seed) { B = new Bitmap(W, H); rnd = new Random(seed); for (int i = 0; i < 12; i++) R[i] = rnd.NextDouble(); }
        static readonly Dictionary<char, Color> Pal = new Dictionary<char, Color> {
            {'k', C(0x3a,0x2a,0x2b)}, {'g', C(0x62,0xad,0x6e)}, {'G', C(0x3f,0x7f,0x4f)}, {'l', C(0x8f,0xcf,0x7a)}, {'y', C(0xc9,0xb4,0x58)}, {'Y', C(0x9c,0x86,0x3c)},
            {'b', C(0x8e,0x5b,0x3a)}, {'B', C(0x5f,0x3b,0x25)}, {'r', C(0xe0,0x5a,0x52)}, {'R', C(0xa8,0x3a,0x3a)}, {'p', C(0xf3,0xa6,0xb8)}, {'P', C(0xd9,0x66,0x7a)},
            {'w', C(0xf6,0xf1,0xe7)}, {'o', C(0xd8,0x77,0x4a)}, {'O', C(0xa9,0x55,0x32)}, {'u', C(0x4e,0x86,0xc8)}, {'U', C(0x2f,0x5b,0x93)}, {'s', C(0x6b,0x4a,0x33)},
            {'t', C(0xc8,0xb8,0x4a)}, {'T', C(0x8a,0x7d,0x2c)}, {'c', C(0x9d,0xc8,0x8a)}, {'m', C(0x7b,0xa5,0x5a)}, {'M', C(0x52,0x7a,0x3a)}, {'e', C(0xe9,0xdf,0xc4)},
            {'h', C(0xe8,0x93,0x66)}, {'d', C(0x7c,0xb7,0xe0)}, {'D', C(0x4b,0x86,0xb8)}, {'Z', C(0xa7,0xab,0xb0)}, {'z', C(0x6d,0x72,0x78)}
        };
        static Color C(int r, int g, int b) { return Color.FromArgb(r, g, b); }
        public static Color Col(char c) { return Pal[c]; }
        public static Color Mix(Color a, Color b, double f) { f = Math.Max(0, Math.Min(1, f)); return Color.FromArgb((int)(a.R + (b.R - a.R) * f), (int)(a.G + (b.G - a.G) * f), (int)(a.B + (b.B - a.B) * f)); }
        public static Color Leaf(char baseC, double wilt) { if (wilt <= 0) return Col(baseC); return Mix(Col(baseC), wilt < 0.6 ? Col('y') : Col('Y'), Math.Min(1, wilt * 1.3)); }

        public void P(double x, double y, double w, double h, Color c)
        {
            int x0 = (int)Math.Round(x), y0 = (int)Math.Round(y), ww = (int)Math.Round(w), hh = (int)Math.Round(h);
            for (int yy = y0; yy < y0 + hh; yy++) for (int xx = x0; xx < x0 + ww; xx++) if (xx >= 0 && xx < W && yy >= 0 && yy < H) B.SetPixel(xx, yy, c);
        }
        public void P(double x, double y, double w, double h, char c) { P(x, y, w, h, Col(c)); }
        public void Clear(int x, int y) { if (x >= 0 && x < W && y >= 0 && y < H) B.SetPixel(x, y, Color.Transparent); }
        public void Disc(double cxd, double cyd, int r, Color c)
        {
            int cx = (int)Math.Round(cxd), cy = (int)Math.Round(cyd);
            for (int yy = -r; yy <= r; yy++) for (int xx = -r; xx <= r; xx++) if (xx * xx + yy * yy <= r * r + r * 0.6) P(cx + xx, cy + yy, 1, 1, c);
        }
        public void ODisc(double cx, double cy, int r, Color c) { Disc(cx, cy, r, Col('k')); Disc(cx, cy, r - 1, c); }
        public void Line(double x0, double y0, double x1, double y1, Color c)
        {
            int n = (int)Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) + 1;
            for (int i = 0; i <= n; i++) { double t = i / (double)Math.Max(1, n); P(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, 1, 1, c); }
        }
    }

    static class Art
    {
        public static readonly Color Key = Color.FromArgb(255, 0, 255);
        const int CX = Cv.CX, SOIL = Cv.SOIL;

        static void Pot(Cv c, string style, bool puddle)
        {
            if (puddle) { c.P(CX - 13, SOIL + 10, 26, 2, 'd'); c.P(CX - 11, SOIL + 11, 22, 1, 'D'); }
            if (style == "teneke")
            {
                c.P(CX - 7, SOIL, 14, 11, 'k'); c.P(CX - 6, SOIL + 1, 12, 9, 't'); c.P(CX - 6, SOIL + 3, 12, 4, 'u'); c.P(CX - 4, SOIL + 4, 8, 2, 'y'); c.P(CX - 6, SOIL + 9, 12, 1, 'T');
                c.P(CX - 7, SOIL, 14, 1, 'T');
            }
            else if (style == "mavi")
            {
                c.P(CX - 7, SOIL, 14, 2, 'k'); c.P(CX - 6, SOIL, 12, 1, 'u');
                c.P(CX - 6, SOIL + 2, 12, 8, 'k'); c.P(CX - 5, SOIL + 2, 10, 7, 'u');
                for (int x = CX - 4; x < CX + 5; x += 3) { c.P(x, SOIL + 4, 1, 1, 'w'); c.P(x + 1, SOIL + 6, 1, 1, 'w'); }
                c.P(CX - 5, SOIL + 9, 10, 1, 'U');
            }
            else
            {
                c.P(CX - 8, SOIL, 16, 3, 'k'); c.P(CX - 7, SOIL + 1, 14, 1, 'o');
                c.P(CX - 6, SOIL + 3, 12, 8, 'k'); c.P(CX - 5, SOIL + 3, 10, 7, 'o'); c.P(CX - 4, SOIL + 4, 2, 5, 'h'); c.P(CX - 5, SOIL + 9, 10, 1, 'O');
            }
            c.P(CX - 6, SOIL, 12, 1, 's');
        }

        static void Sardunya(Cv c, double t, double wilt, double sway, bool bloom)
        {
            if (t < 0.04) { c.P(CX - 1, SOIL - 1, 2, 1, 'B'); return; }
            double h = 3 + t * 22, lean = wilt * 3;
            double tx = CX + sway + lean, ty = SOIL - h;
            c.Line(CX, SOIL, tx, ty, Cv.Col('G'));
            int nb = (int)(t * 7);
            List<PointF> tips = new List<PointF>();
            for (int i = 0; i < nb; i++)
            {
                double f = 0.25 + 0.6 * (i / (double)Math.Max(1, nb));
                double bx = CX + (tx - CX) * f, by = SOIL - h * f;
                int d = i % 2 == 0 ? -1 : 1;
                double ln = (3 + c.R[i] * 4) * Math.Min(1, t * 1.6);
                double ex = bx + d * ln, ey = by - ln * 0.5 + wilt * 3;
                c.Line(bx, by, ex, ey, Cv.Col('G'));
                int r = t > 0.35 ? 3 : 2;
                c.Disc(ex, ey, r, Cv.Col('k')); c.Disc(ex, ey, r - 1, Cv.Leaf('g', wilt));
                if (r > 2) c.P(ex, ey, 1, 1, Cv.Leaf('G', wilt));
                tips.Add(new PointF((float)ex, (float)ey));
            }
            c.Disc(tx, ty, 2, Cv.Col('k')); c.Disc(tx, ty, 1, Cv.Leaf('g', wilt));
            if (bloom && t >= 0.85 && wilt < 0.5)
            {
                List<PointF> cl = new List<PointF>(); cl.Add(new PointF((float)tx, (float)ty));
                for (int i = Math.Max(0, tips.Count - 2); i < tips.Count; i++) cl.Add(tips[i]);
                int n = Math.Min(cl.Count, 1 + (int)((t - 0.85) / 0.05));
                for (int j = 0; j < n; j++)
                {
                    double fx = cl[j].X, fy = cl[j].Y - 3;
                    c.Line(fx, fy + 3, fx, fy, Cv.Col('G'));
                    c.ODisc(fx, fy, 3, Cv.Col('r')); c.P(fx - 1, fy - 1, 1, 1, 'p'); c.P(fx + 1, fy, 1, 1, 'R'); c.P(fx, fy + 1, 1, 1, 'R');
                }
            }
        }
        static void Feslegen(Cv c, double t, double wilt, double sway, bool bloom)
        {
            if (t < 0.04) { c.P(CX - 1, SOIL - 1, 2, 1, 'B'); return; }
            double h = 3 + t * 20, tx = CX + sway + wilt * 3;
            c.Line(CX, SOIL, tx, SOIL - h, Cv.Col('M'));
            int nodes = (int)(h / 4);
            for (int i = 0; i < nodes; i++)
            {
                double y = SOIL - 3 - i * 4, x = CX + (tx - CX) * ((SOIL - y) / h);
                int sz = i < nodes - 1 ? 3 : 2;
                foreach (int d in new[] { -1, 1 })
                {
                    double lx = x + d * (sz + 0.5), ly = y + wilt * 2;
                    Color col = Cv.Leaf('l', wilt);
                    int rx = (int)Math.Round(lx), ry = (int)Math.Round(ly);
                    c.P(rx - 1, ry - 1, 3, 3, 'k'); c.P(d < 0 ? rx - 2 : rx, ry - 1, 3, 2, 'k');
                    c.P(rx - 1, ry - 1, 2, 2, col); c.P(d < 0 ? rx - 2 : rx + 1, ry - 1, 1, 1, col);
                }
            }
            int tX = (int)Math.Round(tx), tY = (int)Math.Round(SOIL - h);
            c.P(tX - 1, tY - 2, 3, 3, 'k'); c.P(tX, tY - 1, 1, 1, Cv.Leaf('l', wilt));
            if (bloom && t >= 0.85 && wilt < 0.5)
            {
                int n = Math.Min(4, 1 + (int)((t - 0.85) / 0.04));
                for (int j = 0; j < n; j++) { c.P(tX - 1, tY - 4 - j * 2, 3, 1, 'w'); c.P(tX, tY - 5 - j * 2, 1, 1, 'e'); }
            }
        }
        static void Kaktus(Cv c, double t, double wilt, double sway, bool bloom)
        {
            if (t < 0.04) { c.P(CX - 1, SOIL - 1, 2, 1, 'G'); return; }
            double h = 4 + t * 20; Color col = Cv.Leaf('m', wilt * 0.7);
            int x0 = CX - 3;
            c.P(x0, SOIL - h, 7, h, 'k'); c.P(x0 + 1, SOIL - h + 1, 5, h - 1, col); c.P(x0 + 1, SOIL - h, 5, 1, 'k');
            c.P(x0 + 2, SOIL - h + 2, 1, h - 3, 'c');
            for (int yy = (int)(SOIL - h + 3); yy < SOIL - 1; yy += 3) { c.P(x0, yy, 1, 1, 'e'); c.P(x0 + 6, yy + 1, 1, 1, 'e'); c.P(x0 + 4, yy + 1, 1, 1, 'M'); }
            if (t > 0.45)
            {
                double a = Math.Min(1, (t - 0.45) / 0.3), ah = 2 + a * 7, ay = SOIL - h * 0.45;
                c.P(x0 - 4, ay, 5, 3, 'k'); c.P(x0 - 3, ay + 1, 4, 1, col);
                c.P(x0 - 4, ay - ah, 4, ah + 3, 'k'); c.P(x0 - 3, ay - ah + 1, 2, ah + 1, col);
            }
            if (t > 0.65)
            {
                double a = Math.Min(1, (t - 0.65) / 0.25), ah = 2 + a * 5, ay = SOIL - h * 0.65;
                c.P(x0 + 6, ay, 5, 3, 'k'); c.P(x0 + 6, ay + 1, 4, 1, col);
                c.P(x0 + 7, ay - ah, 4, ah + 3, 'k'); c.P(x0 + 8, ay - ah + 1, 2, ah + 1, col);
            }
            if (bloom && t >= 0.85 && wilt < 0.5) { double fy = SOIL - h - 2; c.ODisc(x0 + 3, fy, 2, Cv.Col('p')); c.P(x0 + 3, fy, 1, 1, 'y'); }
        }
        static void Monstera(Cv c, double t, double wilt, double sway, bool bloom)
        {
            if (t < 0.04) { c.P(CX - 1, SOIL - 1, 2, 1, 'G'); return; }
            int n = 1 + (int)(t * 5);
            double[] angs = { -0.2, 0.55, -0.75, 0.95, -1.15, 0.25 };
            for (int i = 0; i < n && i < angs.Length; i++)
            {
                double grow = i < n - 1 ? Math.Min(1, t * 5 - i) : Math.Max(0.35, Math.Min(1, t * 5 - i));
                double a = angs[i] + sway * 0.05 + wilt * (angs[i] > 0 ? 0.4 : -0.4);
                double L = (8 + c.R[i] * 8) * grow + 3;
                double ex = CX + Math.Sin(a) * L, ey = SOIL - Math.Cos(a) * L + wilt * 6;
                c.Line(CX, SOIL, ex, ey, Cv.Col('G'));
                int r = (int)(2 + grow * 4);
                double cy = Math.Round(ey) - r + 2;
                c.ODisc(ex, cy, r, Cv.Leaf('G', wilt));
                if (r > 2) c.P(ex, cy - r + 1, 1, r * 2 - 2, Cv.Leaf('g', wilt));
                if (t > 0.7 && r >= 4 && wilt < 0.5)
                {
                    int ix = (int)Math.Round(ex), iy = (int)cy;
                    c.Clear(ix - r + 1, iy); c.Clear(ix + r - 2, iy - 1); c.Clear(ix - 2, iy - r + 2); c.Clear(ix + 1, iy + r - 2);
                }
            }
        }
        static void WaterCan(Cv c, int frame)
        {
            int x = 26, y = 6;
            c.P(x, y + 2, 9, 6, 'k'); c.P(x + 1, y + 3, 7, 4, 'Z'); c.P(x + 2, y + 4, 2, 1, 'w');
            c.P(x + 8, y + 3, 2, 1, 'k'); c.P(x + 9, y + 1, 2, 3, 'k'); c.P(x + 9, y + 2, 1, 1, 'z');
            c.P(x - 5, y + 6, 6, 1, 'k'); c.P(x - 6, y + 7, 2, 1, 'k');
            for (int i = 0; i < 4; i++) { int dy = (frame * 3 + i * 5) % 20; c.P(x - 7 + (i % 2), y + 9 + dy, 1, 2, 'd'); }
        }
        static void Drop(Cv c, bool on) { if (!on) return; int x = 4, y = Cv.SOIL + 2; c.P(x + 1, y, 1, 1, 'D'); c.P(x, y + 1, 3, 3, 'D'); c.P(x + 1, y + 1, 1, 2, 'd'); }
        static void Sparkles(Cv c, int step)
        {
            int[][] pts = { new[] { 8, 20 }, new[] { 31, 14 }, new[] { 12, 8 }, new[] { 28, 28 }, new[] { 20, 4 } };
            for (int i = 0; i < pts.Length; i++) if ((step + i) % 3 == 0) { c.P(pts[i][0], pts[i][1] - 1, 1, 3, 'y'); c.P(pts[i][0] - 1, pts[i][1], 3, 1, 'y'); }
        }

        public static Bitmap Render(string species, int seed, double t, double wilt, string pot, double sway, bool bloom, bool puddle, int canFrame, bool drop, int sparkle)
        {
            Cv c = new Cv(seed);
            using (Graphics g = Graphics.FromImage(c.B)) g.Clear(Color.Transparent);
            if (species == "feslegen") Feslegen(c, t, wilt, sway, bloom);
            else if (species == "kaktus") Kaktus(c, t, wilt, sway, bloom);
            else if (species == "monstera") Monstera(c, t, wilt, sway, bloom);
            else Sardunya(c, t, wilt, sway, bloom);
            Pot(c, pot, puddle);
            if (canFrame >= 0) WaterCan(c, canFrame);
            Drop(c, drop);
            if (sparkle >= 0) Sparkles(c, sparkle);
            return c.B;
        }
        public static Icon TrayIcon(string species, int seed)
        {
            Bitmap b = Render(species, seed, 1, 0, "toprak", 0, true, false, -1, false, -1);
            Bitmap ic = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(ic))
            {
                g.Clear(Color.Transparent); g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(b, new Rectangle(0, 0, 16, 16), new Rectangle(Cv.CX - 13, Cv.SOIL - 23, 26, 26), GraphicsUnit.Pixel);
            }
            return Icon.FromHandle(ic.GetHicon());
        }
    }

    // ================================================================ sesler
    static class Snd
    {
        static byte[] Wav(float[] s)
        {
            int rate = 22050; MemoryStream ms = new MemoryStream(); BinaryWriter w = new BinaryWriter(ms);
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + s.Length * 2); w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data")); w.Write(s.Length * 2);
            foreach (float v in s) w.Write((short)(Math.Max(-1, Math.Min(1, v)) * 30000));
            return ms.ToArray();
        }
        static byte[] water, chime; static Random rnd = new Random();
        public static void Init()
        {
            int n = (int)(22050 * 1.3); float[] a = new float[n]; double lp = 0, peak = 0; double[] raw = new double[n];
            for (int i = 0; i < n; i++)
            {
                double t = i / 22050.0; double x = rnd.NextDouble() * 2 - 1; lp += (x - lp) * 0.25;
                double bub = 0.6 + 0.4 * Math.Sin(2 * Math.PI * (9 + 3 * Math.Sin(t * 5)) * t);
                double env = Math.Min(1, t / 0.15) * Math.Min(1, (1.3 - t) / 0.4);
                raw[i] = (x - lp) * bub * env; peak = Math.Max(peak, Math.Abs(raw[i]));
            }
            for (int i = 0; i < n; i++) a[i] = (float)(raw[i] / peak * 0.12);
            water = Wav(a);
            n = (int)(22050 * 0.9); float[] b = new float[n];
            double[] fs = { 784, 988, 1319 };
            for (int i = 0; i < n; i++)
            {
                double t = i / 22050.0, v = 0;
                for (int k = 0; k < 3; k++) { double st = k * 0.12; if (t > st) v += Math.Sin(2 * Math.PI * fs[k] * (t - st)) * Math.Exp(-(t - st) * 5); }
                b[i] = (float)(v * 0.07);
            }
            chime = Wav(b);
        }
        public static void Play(string which)
        {
            if (!App.St.Sound) return;
            try { new System.Media.SoundPlayer(new MemoryStream(which == "water" ? water : chime)).Play(); } catch { }
        }
    }

    // ================================================================ durum (kayıt)
    class State
    {
        public string Species = "", Pot = "toprak", FertDay = "";
        public int Seed = 7, Scale = 3, X = -1, Y = -1, Picked = 0, Avail = 0;
        public double GrowthH = 0, Water = 70, Wilt = 0, BloomH = 0;
        public DateTime Last = DateTime.Now, Born = DateTime.Now, PauseUntil = DateTime.MinValue, TalkAt = DateTime.MinValue;
        public bool Sound = true, Top = true, ThirstSaid = false, Bloomed = false;
        string path;
        public State(string dir) { path = Path.Combine(dir, "durum.txt"); Load(); }
        static string D(DateTime d) { return d.Ticks.ToString(CultureInfo.InvariantCulture); }
        static DateTime T(string s) { long v; return long.TryParse(s, out v) ? new DateTime(v) : DateTime.Now; }
        static string F(double d) { return d.ToString("R", CultureInfo.InvariantCulture); }
        static double Dbl(string s) { double v; return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : 0; }
        void Load()
        {
            try
            {
                if (!File.Exists(path)) return;
                foreach (string line in File.ReadAllLines(path))
                {
                    int i = line.IndexOf('='); if (i < 0) continue;
                    string k = line.Substring(0, i), v = line.Substring(i + 1); int n;
                    switch (k)
                    {
                        case "tur": Species = v; break;
                        case "saksi": Pot = v; break;
                        case "gubre_gunu": FertDay = v; break;
                        case "tohum": if (int.TryParse(v, out n)) Seed = n; break;
                        case "boyut": if (int.TryParse(v, out n)) Scale = Math.Max(2, Math.Min(6, n)); break;
                        case "x": if (int.TryParse(v, out n)) X = n; break;
                        case "y": if (int.TryParse(v, out n)) Y = n; break;
                        case "toplanan": if (int.TryParse(v, out n)) Picked = n; break;
                        case "hazir": if (int.TryParse(v, out n)) Avail = n; break;
                        case "buyume_saat": GrowthH = Dbl(v); break;
                        case "su": Water = Dbl(v); break;
                        case "solma": Wilt = Dbl(v); break;
                        case "cicek_saat": BloomH = Dbl(v); break;
                        case "son": Last = T(v); break;
                        case "dogum": Born = T(v); break;
                        case "durgun": PauseUntil = T(v); break;
                        case "konusma": TalkAt = T(v); break;
                        case "ses": Sound = v == "1"; break;
                        case "ustte": Top = v == "1"; break;
                        case "susadi": ThirstSaid = v == "1"; break;
                        case "acti": Bloomed = v == "1"; break;
                    }
                }
            }
            catch { }
        }
        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllLines(path, new string[] {
                    "tur=" + Species, "saksi=" + Pot, "gubre_gunu=" + FertDay, "tohum=" + Seed, "boyut=" + Scale, "x=" + X, "y=" + Y,
                    "toplanan=" + Picked, "hazir=" + Avail, "buyume_saat=" + F(GrowthH), "su=" + F(Water), "solma=" + F(Wilt), "cicek_saat=" + F(BloomH),
                    "son=" + D(Last), "dogum=" + D(Born), "durgun=" + D(PauseUntil), "konusma=" + D(TalkAt),
                    "ses=" + (Sound ? 1 : 0), "ustte=" + (Top ? 1 : 0), "susadi=" + (ThirstSaid ? 1 : 0), "acti=" + (Bloomed ? 1 : 0) });
            }
            catch { }
        }
    }

    // ================================================================ konuşma balonu
    class Bubble : Form
    {
        string text = ""; Font font = new Font("Segoe UI", 10f); public DateTime Until;
        public Bubble()
        {
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(0xf6, 0xed, 0xdc); DoubleBuffered = true; Click += delegate { Hide(); };
        }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x80 | 0x08000000 | 0x8; return cp; } }
        public void Say(string t, double seconds)
        {
            text = t; Until = DateTime.Now.AddSeconds(seconds);
            using (Graphics g = CreateGraphics())
            {
                SizeF s = g.MeasureString(text, font, 240);
                int w = (int)s.Width + 26, h = (int)s.Height + 26; Size = new Size(w, h);
                GraphicsPath p = new GraphicsPath(); int r = 12, bh = h - 10;
                p.AddArc(0, 0, r, r, 180, 90); p.AddArc(w - r - 1, 0, r, r, 270, 90); p.AddArc(w - r - 1, bh - r - 1, r, r, 0, 90);
                p.AddLine(w / 2 + 8, bh - 1, w / 2, h); p.AddLine(w / 2, h, w / 2 - 4, bh - 1);
                p.AddArc(0, bh - r - 1, r, r, 90, 90); p.CloseFigure(); Region = new Region(p);
            }
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(0x3a, 0x2a, 0x2b))) e.Graphics.DrawString(text, font, b, new RectangleF(12, 9, Width - 22, Height - 20));
        }
    }

    // ================================================================ bakım paneli
    class Panel : Form
    {
        public DateTime HiddenAt = DateTime.MinValue;
        Label title, info; Bar bar; Button bWater, bFert, bTalk, bPick; FlowLayoutPanel flow;
        public Panel()
        {
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(0xf6, 0xed, 0xdc); Padding = new Padding(14); Width = 290;
            Font = new Font("Segoe UI", 9.5f);
            title = new Label { AutoSize = false, Height = 26, Dock = DockStyle.Top, Font = new Font("Segoe UI Semibold", 12.5f), ForeColor = Color.FromArgb(0x3a, 0x2a, 0x2b) };
            info = new Label { AutoSize = false, Height = 58, Dock = DockStyle.Top, ForeColor = Color.FromArgb(0x6e, 0x5a, 0x55) };
            bar = new Bar { Height = 22, Dock = DockStyle.Top };
            flow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 78, Padding = new Padding(0, 8, 0, 0) };
            bWater = Btn("Sula", delegate { App.Water(); });
            bFert = Btn("Gübre ver", delegate { App.Fertilize(); });
            bTalk = Btn("Konuş", delegate { App.TalkTo(); });
            bPick = Btn("Topla", delegate { App.Pick(); });
            flow.Controls.AddRange(new Control[] { bWater, bFert, bTalk, bPick });
            Controls.Add(flow); Controls.Add(bar); Controls.Add(info); Controls.Add(title);
            Height = 26 + 58 + 22 + 78 + 28;
            Paint += delegate (object s, PaintEventArgs e) { using (Pen p = new Pen(Color.FromArgb(0xd9, 0xc6, 0xa5), 2)) e.Graphics.DrawRectangle(p, 1, 1, Width - 3, Height - 3); };
        }
        Button Btn(string t, EventHandler h)
        {
            Button b = new Button { Text = t, Width = 120, Height = 30, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0xe2, 0xb1, 0x3c), ForeColor = Color.FromArgb(0x3a, 0x2a, 0x2b), Margin = new Padding(0, 0, 6, 6), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; b.Click += h; b.Click += delegate { Refresh2(); };
            return b;
        }
        public void Refresh2()
        {
            State st = App.St; Species sp = Species.Get(st.Species);
            int day = (int)(DateTime.Now.Date - st.Born.Date).TotalDays + 1;
            title.Text = sp.Name + " · " + App.StageName();
            string s = day + ". gün";
            if (st.Water < 15) s += " · Çok susadı, yaprakları sarkıyor!";
            else if (st.Water < 30) s += " · Su istiyor.";
            else if (DateTime.Now < st.PauseUntil) s += " · Toprak çamur, biraz dinleniyor.";
            else s += " · Keyfi yerinde.";
            double t = Math.Min(1, st.GrowthH / sp.TotalH);
            s += "\nBüyüme: %" + (int)Math.Round(t * 100) + (st.Bloomed ? " · Toplanan " + sp.FlowerWord + ": " + st.Picked : "");
            info.Text = s;
            bar.Value = st.Water; bar.Invalidate();
            bFert.Enabled = st.FertDay != DateTime.Now.ToString("yyyy-MM-dd"); bFert.Text = bFert.Enabled ? "Gübre ver" : "Gübre (yarın)";
            bPick.Enabled = st.Avail > 0; bPick.Text = st.Avail > 0 ? "Topla (" + st.Avail + ")" : "Topla";
            Invalidate();
        }
        protected override bool ShowWithoutActivation { get { return false; } }
    }
    class Bar : Control
    {
        public double Value;
        public Bar() { DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(0xea, 0xdb, 0xc1))) g.FillRectangle(b, 0, 6, Width - 60, 10);
            Color c = Value < 15 ? Color.FromArgb(0xc2, 0x25, 0x3d) : Value < 30 ? Color.FromArgb(0xdd, 0x6a, 0x1f) : Color.FromArgb(0x4b, 0x86, 0xb8);
            using (SolidBrush b = new SolidBrush(c)) g.FillRectangle(b, 0, 6, (float)((Width - 60) * Math.Max(0, Math.Min(100, Value)) / 100), 10);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(0x6e, 0x5a, 0x55))) g.DrawString("Su %" + (int)Value, Font, b, Width - 56, 3);
        }
    }

    // ================================================================ tür seçimi (ilk açılış)
    class Picker : Form
    {
        public Picker()
        {
            Text = "Saksı · Bitkini seç"; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(0xf6, 0xed, 0xdc); Font = new Font("Segoe UI", 9.5f); ClientSize = new Size(620, 330); TopMost = true;
            Label h = new Label { Text = "Hangi bitkiyi yetiştirelim?", Font = new Font("Segoe UI Semibold", 14f), AutoSize = true, Location = new Point(18, 14), ForeColor = Color.FromArgb(0x3a, 0x2a, 0x2b) };
            Label h2 = new Label { Text = "Gerçek zamanla, günler içinde büyür. Sulamayı unutma; mola verdikçe güneşlenip daha hızlı büyür.", AutoSize = false, Size = new Size(590, 22), Location = new Point(20, 46), ForeColor = Color.FromArgb(0x6e, 0x5a, 0x55) };
            Controls.Add(h); Controls.Add(h2);
            for (int i = 0; i < Species.All.Length; i++)
            {
                Species sp = Species.All[i];
                Bitmap big = new Bitmap(Cv.W * 2, Cv.H * 2);
                using (Graphics g = Graphics.FromImage(big))
                {
                    g.Clear(Color.FromArgb(0xfd, 0xf7, 0xec)); g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
                    g.DrawImage(Art.Render(sp.Key, 7, 1, 0, "toprak", 0, true, false, -1, false, -1), new Rectangle(0, 0, Cv.W * 2, Cv.H * 2));
                }
                Button b = new Button { Image = big, Text = sp.Name, TextImageRelation = TextImageRelation.ImageAboveText, Size = new Size(140, 168), Location = new Point(18 + i * 150, 76), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0xfd, 0xf7, 0xec), Font = new Font("Segoe UI Semibold", 10f), Cursor = Cursors.Hand };
                b.FlatAppearance.BorderColor = Color.FromArgb(0xd9, 0xc6, 0xa5);
                Label d = new Label { Text = sp.Desc, AutoSize = false, Size = new Size(140, 70), Location = new Point(18 + i * 150, 250), ForeColor = Color.FromArgb(0x6e, 0x5a, 0x55), Font = new Font("Segoe UI", 8.5f) };
                string key = sp.Key;
                b.Click += delegate { Tag = key; DialogResult = DialogResult.OK; Close(); };
                Controls.Add(b); Controls.Add(d);
            }
        }
    }

    // ================================================================ saksı penceresi
    class Pot : Form
    {
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        bool down, moved; Point grab, downAt; double phase; public int CanFrame = -1, Sparkle = -1; double canT, sparkT;
        bool hiddenFs;
        public Bubble Bub = new Bubble();
        int S { get { return App.St.Scale; } }
        public Pot()
        {
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual;
            BackColor = Art.Key; TransparencyKey = Art.Key; DoubleBuffered = true; TopMost = App.St.Top;
            Resize2();
            MouseDown += delegate (object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { down = true; moved = false; grab = e.Location; downAt = Cursor.Position; } };
            MouseMove += delegate (object s, MouseEventArgs e)
            {
                if (!down) return; Point c = Cursor.Position;
                if (!moved && Math.Abs(c.X - downAt.X) + Math.Abs(c.Y - downAt.Y) > 5) moved = true;
                if (moved) { Location = new Point(c.X - grab.X, c.Y - grab.Y); PlaceBubble(); }
            };
            MouseUp += delegate (object s, MouseEventArgs e)
            {
                if (!down) return; down = false;
                if (moved) { App.St.X = Left; App.St.Y = Top; App.St.Save(); } else App.TogglePanel();
            };
            timer.Interval = 120; timer.Tick += delegate { try { Tick(); } catch (Exception ex) { App.Log(ex.ToString()); } }; timer.Start();
        }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x80 | 0x08000000; return cp; } }
        public void Resize2()
        {
            Size = new Size(Cv.W * S, Cv.H * S);
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int x = App.St.X, y = App.St.Y;
            bool ok = false; foreach (Screen sc in Screen.AllScreens) if (sc.WorkingArea.Contains(new Point(x + Width / 2, y + Height - 4))) ok = true;
            if (x < 0 || !ok) { x = wa.Right - Width - 220; y = wa.Bottom - Height; }
            Location = new Point(x, y); Invalidate();
        }
        public void ResetPos() { App.St.X = -1; App.St.Y = -1; Resize2(); App.St.Save(); }
        void Tick()
        {
            phase += 0.12;
            if (CanFrame >= 0) { canT += 0.12; CanFrame = (int)(canT / 0.12); if (canT > 1.6) { CanFrame = -1; canT = 0; } }
            if (Sparkle >= 0) { sparkT += 0.12; Sparkle = (int)(sparkT / 0.25); if (sparkT > 2.5) { Sparkle = -1; sparkT = 0; } }
            FullscreenCheck();
            if (Bub.Visible && DateTime.Now > Bub.Until) Bub.Hide();
            App.PanelOutsideCheck();
            Invalidate();
        }
        void FullscreenCheck()
        {
            IntPtr fg = Native.GetForegroundWindow(); bool fs = false;
            if (fg != IntPtr.Zero && fg != Handle)
            {
                string cls = Native.ClassOf(fg);
                if (cls != "Progman" && cls != "WorkerW")
                {
                    Native.RECT r; Native.GetWindowRect(fg, out r); Rectangle b = Screen.FromHandle(fg).Bounds;
                    fs = r.L <= b.Left && r.T <= b.Top && r.R >= b.Right && r.B >= b.Bottom;
                }
            }
            if (fs && !hiddenFs) { hiddenFs = true; Hide(); Bub.Hide(); }
            else if (!fs && hiddenFs) { hiddenFs = false; Show(); }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            State st = App.St; Species sp = Species.Get(st.Species);
            double t = Math.Min(1, st.GrowthH / sp.TotalH);
            double sway = Math.Sin(phase * 0.6) * 0.6 * (1 - st.Wilt);
            bool drop = st.Water < 25 && ((int)(phase * 2) % 2 == 0);
            using (Bitmap b = Art.Render(st.Species, st.Seed, t, st.Wilt, st.Pot, sway, true, DateTime.Now < st.PauseUntil, CanFrame, drop, Sparkle))
            {
                e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor; e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
                e.Graphics.DrawImage(b, new Rectangle(0, 0, Cv.W * S, Cv.H * S));
            }
        }
        public void Say(string t, double sec) { if (!Visible) return; Bub.Say(t, sec); PlaceBubble(); if (!Bub.Visible) Bub.Show(); }
        void PlaceBubble() { int a = App.PanelTop(); Bub.Location = new Point(Left + Width / 2 - Bub.Width / 2, (a > 0 ? a : PlantTop()) - Bub.Height); }
        public int PlantTop()
        {
            Species sp = Species.Get(App.St.Species); double t = Math.Min(1, App.St.GrowthH / sp.TotalH);
            double h = t < 0.04 ? 2 : 6 + t * 26; if (sp.Key == "monstera") h = 6 + t * 18;
            return Top + (int)(Math.Max(4, Cv.SOIL - h - 3) * S);
        }
    }

    // ================================================================ uygulama
    public static class App
    {
        internal static State St; static Pot pot; static Panel panel; static NotifyIcon tray; static string dir, log, script;
        static double activeSec; static bool away; static Random rnd = new Random();
        public static void Log(string s) { try { File.AppendAllText(log, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + s + Environment.NewLine); } catch { } }

        public static void Run(string scriptPath)
        {
            script = scriptPath;
            log = Path.Combine(Path.GetDirectoryName(script), "saksi-hata.log");
            dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SaksiMasaustu");
            Directory.CreateDirectory(dir);
            EventWaitHandle quit = new EventWaitHandle(false, EventResetMode.AutoReset, "SaksiMasaustuKapat");
            bool created; Mutex mx = new Mutex(true, "SaksiMasaustu", out created);
            if (!created) { quit.Set(); try { created = mx.WaitOne(4000); } catch (AbandonedMutexException) { created = true; } if (!created) return; }
            try
            {
                Native.SetProcessDPIAware();
                Application.EnableVisualStyles();
                St = new State(dir);
                Snd.Init();
                if (St.Species == "") { if (!NewPlant(true)) return; }
                CatchUp();
                pot = new Pot(); pot.Show();
                panel = new Panel();
                BuildTray();
                InstallHook();
                System.Windows.Forms.Timer life = new System.Windows.Forms.Timer(); life.Interval = 1000;
                life.Tick += delegate { try { Live(1.0 / 3600.0); } catch (Exception ex) { Log(ex.ToString()); } };
                life.Start();
                System.Windows.Forms.Timer qt = new System.Windows.Forms.Timer(); qt.Interval = 500;
                qt.Tick += delegate { if (quit.WaitOne(0)) { St.Save(); tray.Visible = false; Application.Exit(); } }; qt.Start();
                Application.ThreadException += delegate (object s, ThreadExceptionEventArgs e) { Log(e.Exception.ToString()); };
                Application.ApplicationExit += delegate { St.Save(); };
                Application.Run();
            }
            catch (Exception ex) { Log(ex.ToString()); }
            finally { if (hook != IntPtr.Zero) Native.UnhookWindowsHookEx(hook); if (tray != null) tray.Visible = false; try { mx.ReleaseMutex(); } catch { } GC.KeepAlive(mx); }
        }

        static bool NewPlant(bool first)
        {
            Picker p = new Picker();
            if (p.ShowDialog() != DialogResult.OK) return false;
            string k = (string)p.Tag;
            St.Species = k; St.Seed = rnd.Next(1, 99999); St.GrowthH = 0; St.Water = 70; St.Wilt = 0; St.BloomH = 0; St.Avail = 0;
            St.Born = DateTime.Now; St.Last = DateTime.Now; St.PauseUntil = DateTime.MinValue; St.Bloomed = false; St.ThirstSaid = false; St.FertDay = "";
            if (St.Pot != "toprak" && St.Picked == 0) St.Pot = "toprak";
            St.Save();
            if (!first)
            {
                tray.Icon = Art.TrayIcon(St.Species, St.Seed);
                pot.Say(Species.Get(k).Name + " ekildi. İlk filiz birkaç saat içinde çıkar.", 8);
            }
            else Timer2(1200, delegate { pot.Say(Species.Get(k).Name + " ekildi! Bana tıklarsan bakım paneli açılır. Sürükleyip istediğin yere koyabilirsin.", 12); });
            return true;
        }
        static void Timer2(int ms, Action a)
        {
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer(); t.Interval = ms;
            t.Tick += delegate { t.Stop(); t.Dispose(); a(); }; t.Start();
        }

        // ------------------------------------------------------------ yaşam
        static void CatchUp()
        {
            double h = (DateTime.Now - St.Last).TotalHours;
            if (h <= 0) return;
            h = Math.Min(h, 24 * 30);
            while (h > 0) { double step = Math.Min(0.25, h); Grow(step, false); h -= step; }
            St.Last = DateTime.Now; St.Save();
        }
        static int StageIdx(double t) { return t < 0.04 ? 0 : t < 0.2 ? 1 : t < 0.45 ? 2 : t < 0.7 ? 3 : t < 0.85 ? 4 : 5; }
        public static string StageName()
        {
            Species sp = Species.Get(St.Species); double t = Math.Min(1, St.GrowthH / sp.TotalH);
            string[] n = { "Tohum", "Filiz", "Fide", "Genç bitki", "Olgun", sp.Key == "monstera" ? "Delikli yapraklar" : "Çiçekte" };
            return n[StageIdx(t)];
        }
        static void Grow(double dtH, bool live)
        {
            Species sp = Species.Get(St.Species);
            double before = Math.Min(1, St.GrowthH / sp.TotalH);
            St.Water = Math.Max(0, St.Water - sp.Decay * dtH);
            bool paused = DateTime.Now < St.PauseUntil && live;
            if (St.Water >= 15 && !paused)
            {
                St.GrowthH += dtH * (St.Water >= 35 ? 1.0 : 0.6);
                St.Wilt = Math.Max(0, St.Wilt - dtH / 6.0);
                if (St.GrowthH >= sp.TotalH) { St.BloomH += dtH; if (St.BloomH >= 24) { St.BloomH -= 24; St.Avail = Math.Min(3, St.Avail + 1); } }
            }
            else if (St.Water < 15) St.Wilt = Math.Min(1, St.Wilt + dtH / 24.0);
            double after = Math.Min(1, St.GrowthH / sp.TotalH);
            if (live && StageIdx(after) > StageIdx(before))
            {
                Snd.Play("chime");
                string msg = sp.Name + " büyüdü: " + StageName() + "!";
                if (StageIdx(after) == 5)
                {
                    msg = sp.Key == "monstera" ? "Deve tabanının yaprakları delik delik oldu, tam olgun!" : sp.Name + " çiçek açtı!";
                    if (!St.Bloomed) { St.Bloomed = true; St.Avail = Math.Max(St.Avail, 1); msg += " Yeni saksı açıldı: zeytinyağı tenekesi."; }
                }
                pot.Say(msg, 10); pot.Sparkle = 0;
                if (tray != null) tray.ShowBalloonTip(5000, "Saksı", msg, ToolTipIcon.None);
            }
        }
        static void Live(double dtH)
        {
            Grow(dtH, true);
            St.Last = DateTime.Now;
            // susadı
            if (St.Water < 25 && !St.ThirstSaid)
            {
                St.ThirstSaid = true;
                string n = Species.Get(St.Species).Name;
                pot.Say(n + " susadı. Bana tıklayıp sulayabilirsin.", 10);
                tray.ShowBalloonTip(6000, "Saksı", n + " susadı, su vermeyi unutma.", ToolTipIcon.None);
            }
            // mola güneşi
            double idle = Native.IdleSeconds();
            if (idle < 60) { if (away) { away = false; if (activeSec >= 40 * 60) SunBonus(); activeSec = 0; } activeSec += 1; }
            else if (idle >= 300 && !away) { away = true; }
            if ((int)(DateTime.Now.Second) == 0) St.Save();
            if (panel != null && panel.Visible && DateTime.Now.Second % 5 == 0) panel.Refresh2();
        }
        static void SunBonus()
        {
            St.GrowthH += 1.5; St.Save(); pot.Sparkle = 0;
            pot.Say("Mola iyi geldi! Ben de biraz güneşlendim.", 8);
        }

        // ------------------------------------------------------------ bakım
        public static void Water()
        {
            Species sp = Species.Get(St.Species);
            pot.CanFrame = 0; Snd.Play("water");
            St.Water += sp.WaterAdd;
            if (St.Water > 100)
            {
                St.Water = 100; St.PauseUntil = DateTime.Now.AddHours(sp.OverPause);
                pot.Say(sp.Key == "kaktus" ? "Fazla su! Kaktüs küstü; " + (int)sp.OverPause + " saat büyümeyecek." : "Fazla su, toprak çamur oldu. Birkaç saat dinlenecek.", 9);
            }
            else pot.Say(St.Water > 80 ? "Oh be, kana kana içtim." : "Teşekkürler, biraz daha olabilirdi.", 5);
            if (St.Water >= 50) St.ThirstSaid = false;
            St.Save();
        }
        public static void Fertilize()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            if (St.FertDay == today) return;
            if (St.Water < 15) { pot.Say("Önce su lazım, kuru toprağa gübre olmaz.", 6); return; }
            St.FertDay = today; St.GrowthH += 3; pot.Sparkle = 0; St.Save();
            pot.Say("Gübre verdin. Bugün daha hızlı büyüyeceğim!", 6);
        }
        public static void TalkTo()
        {
            Species sp = Species.Get(St.Species);
            string line = sp.Talk[rnd.Next(sp.Talk.Length)];
            if ((DateTime.Now - St.TalkAt).TotalMinutes >= 60) { St.GrowthH += 0.2; St.TalkAt = DateTime.Now; St.Save(); }
            pot.Say(line, 6);
        }
        public static void Pick()
        {
            if (St.Avail <= 0) return;
            Species sp = Species.Get(St.Species);
            St.Avail--; St.Picked++;
            string msg = "Bir " + sp.FlowerWord + " topladın. Toplam: " + St.Picked + ".";
            if (St.Picked == 3) msg += " Yeni saksı açıldı: mavi çini.";
            pot.Say(msg, 7); pot.Sparkle = 0; Snd.Play("chime"); St.Save();
        }
        static Native.HookProc hookProc; static IntPtr hook = IntPtr.Zero; static bool clickPending; static Point clickAt;
        static void InstallHook()
        {
            try
            {
                hookProc = delegate (int code, IntPtr w, IntPtr l)
                {
                    if (code >= 0) { int m = w.ToInt32(); if (m == 0x201 || m == 0x204) { clickAt = new Point(Marshal.ReadInt32(l, 0), Marshal.ReadInt32(l, 4)); clickPending = true; } }
                    return Native.CallNextHookEx(hook, code, w, l);
                };
                hook = Native.SetWindowsHookEx(14, hookProc, Native.GetModuleHandle(null), 0);
                if (hook == IntPtr.Zero) Log("Fare kancası kurulamadı: " + Marshal.GetLastWin32Error());
            }
            catch (Exception ex) { Log("Fare kancası: " + ex.Message); }
        }
        public static void PanelOutsideCheck()
        {
            if (!clickPending) return; clickPending = false;
            if (panel == null || !panel.Visible) return;
            Point c = clickAt;
            if (!panel.Bounds.Contains(c) && !pot.Bounds.Contains(c)) { panel.Hide(); panel.HiddenAt = DateTime.Now; }
        }
        public static int PanelTop() { return panel != null && panel.Visible && panel.Top < pot.Top ? panel.Top - 2 : 0; }
        public static void TogglePanel()
        {
            if (panel.Visible) { panel.Hide(); return; }
            if ((DateTime.Now - panel.HiddenAt).TotalMilliseconds < 350) return;
            panel.Refresh2();
            Rectangle wa = Screen.FromControl(pot).WorkingArea;
            int x = Math.Max(wa.Left + 8, Math.Min(wa.Right - panel.Width - 8, pot.Left + pot.Width / 2 - panel.Width / 2));
            int y = pot.PlantTop() - panel.Height - 6; if (y < wa.Top) y = pot.Bottom + 6;
            pot.Bub.Hide(); panel.Location = new Point(x, y); panel.Show(); panel.Activate();
        }

        // ------------------------------------------------------------ tepsi
        static ToolStripMenuItem Item(string text, EventHandler h) { ToolStripMenuItem i = new ToolStripMenuItem(text); if (h != null) i.Click += h; return i; }
        static void BuildTray()
        {
            tray = new NotifyIcon { Icon = Art.TrayIcon(St.Species, St.Seed), Text = "Saksı", Visible = true };
            ContextMenuStrip m = new ContextMenuStrip();
            m.Items.Add(Item("Bakım paneli", delegate { TogglePanel(); }));
            m.Items.Add(Item("Sula", delegate { Water(); }));
            m.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem pots = new ToolStripMenuItem("Saksı");
            m.Items.Add(pots);
            pots.DropDownOpening += delegate
            {
                pots.DropDownItems.Clear();
                string[][] list = { new[] { "toprak", "Toprak saksı", "1" }, new[] { "teneke", "Zeytinyağı tenekesi", St.Bloomed ? "1" : "0" }, new[] { "mavi", "Mavi çini", St.Picked >= 3 ? "1" : "0" } };
                foreach (string[] p in list)
                {
                    string key = p[0];
                    ToolStripMenuItem it = Item(p[1] + (p[2] == "1" ? "" : " (kilitli)"), delegate { St.Pot = key; St.Save(); });
                    it.Enabled = p[2] == "1"; it.Checked = St.Pot == key; pots.DropDownItems.Add(it);
                }
            };
            pots.DropDownItems.Add("...");
            ToolStripMenuItem fresh = new ToolStripMenuItem("Yeni bitki ek");
            fresh.DropDownItems.Add(Item("Bitki seç...", delegate
            {
                if (MessageBox.Show("Şu anki bitkin gidecek ve yeni bir tohum ekilecek. Emin misin?", "Saksı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) NewPlant(false);
            }));
            m.Items.Add(fresh);
            ToolStripMenuItem size = new ToolStripMenuItem("Boyut");
            string[] names = { "Küçük", "Orta", "Büyük", "Çok büyük" }; int[] vals = { 2, 3, 4, 5 };
            for (int i = 0; i < 4; i++)
            {
                int v = vals[i]; ToolStripMenuItem it = Item(names[i], null); it.Checked = St.Scale == v;
                it.Click += delegate { St.Scale = v; St.Save(); pot.Resize2(); foreach (ToolStripMenuItem x in size.DropDownItems) x.Checked = x == it; };
                size.DropDownItems.Add(it);
            }
            m.Items.Add(size);
            ToolStripMenuItem top = Item("Her zaman üstte", null); top.CheckOnClick = true; top.Checked = St.Top;
            top.CheckedChanged += delegate { St.Top = top.Checked; pot.TopMost = St.Top; St.Save(); };
            m.Items.Add(top);
            ToolStripMenuItem snd = Item("Sesler", null); snd.CheckOnClick = true; snd.Checked = St.Sound;
            snd.CheckedChanged += delegate { St.Sound = snd.Checked; St.Save(); };
            m.Items.Add(snd);
            ToolStripMenuItem st = Item("Windows açılınca başlat", null); st.CheckOnClick = true; st.Checked = File.Exists(StartupLink());
            st.CheckedChanged += delegate { SetStartup(st.Checked); };
            m.Items.Add(st);
            m.Items.Add(Item("Konumu sıfırla", delegate { pot.ResetPos(); }));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(Item("Çıkış", delegate { St.Save(); tray.Visible = false; Application.Exit(); }));
            tray.ContextMenuStrip = m;
            tray.MouseClick += delegate (object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) TogglePanel(); };
        }
        static string StartupLink() { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Saksi.lnk"); }
        static void SetStartup(bool on)
        {
            try
            {
                string lnk = StartupLink();
                if (!on) { if (File.Exists(lnk)) File.Delete(lnk); return; }
                Type t = Type.GetTypeFromProgID("WScript.Shell"); object sh = Activator.CreateInstance(t);
                object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { lnk }); Type lt = sc.GetType();
                string ps = Path.Combine(Environment.SystemDirectory, "wscript.exe");
                lt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { ps });
                lt.InvokeMember("Arguments", BindingFlags.SetProperty, null, sc, new object[] { "\"" + Path.Combine(Path.GetDirectoryName(script), "Saksi.vbs") + "\"" });
                lt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { Path.GetDirectoryName(script) });
                lt.InvokeMember("WindowStyle", BindingFlags.SetProperty, null, sc, new object[] { 7 });
                lt.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { "Saksı masaüstü bitkisi" });
                lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
            }
            catch (Exception ex) { Log("Başlangıç kısayolu: " + ex.Message); }
        }
    }
}
