using UnityEngine;

namespace HordeLab
{
    /// <summary>
    /// Logo studio Orostride bản pixel (theo phong cách game): núi đỏ 2 nửa sáng/tối, tuyết trên đỉnh, vương miện vàng,
    /// chữ O pixel ở giữa, bên dưới chữ "Orostride" và "STUDIO" vẽ từng ô. Hiện ở màn mở đầu game.
    /// Toạ độ núi theo bản thiết kế (đơn vị thiết kế), 4 đơn vị = 3 pixel để núi to hơn chữ đúng như bản duyệt.
    /// </summary>
    public static partial class PixelArt
    {
        public static Color32 StudioBg => Rgb(8, 5, 10);          // nền đen (trùng màu lớp chuyển cảnh)

        public static Canvas DrawStudioLogo()
        {
            const int W = 134, H = 171, ex = 1;              // ex: lề trái của núi (pixel)
            var s = new Canvas(W, H);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) s.Set(x, y, StudioBg);

            // ô chữ nhật theo đơn vị thiết kế → pixel (x lệch 2 để mọi bậc núi rơi đúng ô, bậc 8x16 → 6x12 pixel)
            int Px(int u) => Mathf.RoundToInt((u - 2) * 0.75f);
            int Py(int u) => Mathf.RoundToInt(u * 0.75f);
            void R(int x, int y, int w, int h, Color32 c)
            {
                for (int py = Py(y); py < Py(y + h); py++)
                    for (int px = Px(x); px < Px(x + w); px++) s.Set(ex + px, py, c);
            }
            void Row(int y0, int y1, int x0, int x1, Color32 c) => R(x0, y0, x1 - x0, y1 - y0, c);

            Color32 redL = Rgb(224, 82, 66), redD = Rgb(154, 37, 30), sideL = Rgb(169, 50, 41), sideD = Rgb(110, 30, 24);
            Color32 snowL = Rgb(248, 230, 227), snowD = Rgb(232, 199, 193), gold = Rgb(232, 178, 58);

            // 2 núi nhỏ hai bên
            Row(84, 100, 30, 38, sideL); Row(100, 116, 30, 46, sideL); Row(116, 132, 22, 54, sideL); Row(132, 148, 14, 62, sideL); Row(148, 164, 6, 62, sideL);
            Row(84, 100, 142, 150, sideD); Row(100, 116, 134, 150, sideD); Row(116, 132, 126, 158, sideD); Row(132, 148, 118, 166, sideD); Row(148, 164, 118, 174, sideD);
            // núi chính: bậc thang, nửa trái sáng, nửa phải tối
            for (int k = 0; k < 9; k++)
            {
                int y = 20 + 16 * k, hw = 8 * (k + 1);
                R(90 - hw, y, hw, 16, redL);
                R(90, y, hw, 16, redD);
            }
            // tuyết
            Row(20, 36, 82, 90, snowL); Row(36, 52, 74, 90, snowL); Row(52, 60, 66, 90, snowL); Row(60, 68, 74, 82, snowL);
            Row(20, 36, 90, 98, snowD); Row(36, 52, 90, 106, snowD); Row(52, 60, 90, 114, snowD); Row(60, 68, 90, 98, snowD);
            // vương miện
            R(78, 12, 24, 6, gold); R(78, 4, 4, 8, gold); R(88, 0, 4, 12, gold); R(98, 4, 4, 8, gold);
            // chữ O
            Color32 white = Rgb(255, 255, 255);
            R(82, 92, 16, 32, white); R(74, 100, 32, 16, white);
            R(82, 100, 8, 16, redL); R(90, 100, 8, 16, redD);

            // chữ "Orostride": nét 2 ô, mỗi ô 2x2 pixel
            string[][] word =
            {
                new[] { ".####.", "##..##", "##..##", "##..##", "##..##", "##..##", "##..##", "##..##", ".####." },   // O
                new[] { "", "", "", "##.##", "####.", "##...", "##...", "##...", "##..." },                            // r
                new[] { "", "", "", ".####.", "##..##", "##..##", "##..##", "##..##", ".####." },                      // o
                new[] { "", "", "", ".####", "##...", ".###.", "...##", "...##", "####." },                            // s
                new[] { "", ".##.", ".##.", "####", ".##.", ".##.", ".##.", ".##.", "..##" },                         // t
                new[] { "", "", "", "##.##", "####.", "##...", "##...", "##...", "##..." },                            // r
                new[] { "", "##", "", "##", "##", "##", "##", "##", "##" },                                            // i
                new[] { "....##", "....##", "....##", ".#####", "##..##", "##..##", "##..##", "##..##", ".#####" },    // d
                new[] { "", "", "", ".####.", "##..##", "##..##", "######", "##....", ".#####" },                      // e
            };
            Color32 ink = Rgb(232, 106, 90), inkD = Rgb(217, 153, 143);   // chữ sáng hơn cho nổi trên nền đen
            int total = -1;
            foreach (var g in word) { int w = 0; foreach (var r in g) w = Mathf.Max(w, r.Length); total += w + 1; }
            int cx = (W - total * 2) / 2, ty = 133;
            foreach (var g in word)
            {
                int w = 0; foreach (var r in g) w = Mathf.Max(w, r.Length);
                for (int ry = 0; ry < g.Length; ry++)
                    for (int rx = 0; rx < g[ry].Length; rx++)
                        if (g[ry][rx] == '#')
                            for (int d = 0; d < 4; d++) s.Set(cx + rx * 2 + (d & 1), ty + ry * 2 + (d >> 1), ink);
                cx += (w + 1) * 2;
            }

            // "STUDIO": chữ 3x5, mỗi ô 2x2 pixel, giãn chữ rộng
            string[][] studio =
            {
                new[] { "###", "#..", "###", "..#", "###" },
                new[] { "###", ".#.", ".#.", ".#.", ".#." },
                new[] { "#.#", "#.#", "#.#", "#.#", "###" },
                new[] { "##.", "#.#", "#.#", "#.#", "##." },
                new[] { "###", ".#.", ".#.", ".#.", "###" },
                new[] { "###", "#.#", "#.#", "#.#", "###" },
            };
            const int gap = 4;
            int sx = (W - (studio.Length * 6 + (studio.Length - 1) * gap)) / 2, sy = 157;
            foreach (var g in studio)
            {
                for (int ry = 0; ry < 5; ry++)
                    for (int rx = 0; rx < 3; rx++)
                        if (g[ry][rx] == '#')
                            for (int d = 0; d < 4; d++) s.Set(sx + rx * 2 + (d & 1), sy + ry * 2 + (d >> 1), inkD);
                sx += 6 + gap;
            }
            return s;
        }

        public static Texture2D StudioLogoTexture()
        {
            var t = DrawStudioLogo().ToTexture("StudioLogo");
            t.filterMode = FilterMode.Point;
            return t;
        }
    }
}
