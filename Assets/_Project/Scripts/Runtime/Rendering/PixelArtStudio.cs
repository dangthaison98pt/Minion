using UnityEngine;

namespace HordeLab
{
    /// <summary>
    /// Logo studio Orostride bản pixel (theo phong cách game): núi đỏ 2 nửa sáng/tối, tuyết trên đỉnh, vương miện vàng,
    /// chữ O pixel ở giữa, bên dưới chữ "Orostride" và "STUDIO" vẽ từng ô. Hiện ở màn mở đầu game, có hoạt cảnh:
    /// núi xếp từng bậc từ dưới lên → tuyết phủ đỉnh → vương miện rơi xuống nảy nhẹ, lấp lánh → chữ O bật sáng →
    /// chữ hiện lần lượt → vệt sáng quét chéo qua núi.
    /// Toạ độ núi theo bản thiết kế (đơn vị thiết kế), 4 đơn vị = 3 pixel để núi to hơn chữ đúng như bản duyệt.
    /// </summary>
    public static partial class PixelArt
    {
        public const int StudioW = 134, StudioH = 171;
        /// <summary>Thời điểm (giây) hoạt cảnh logo vẽ xong hết.</summary>
        public const float StudioAnimEnd = 2.75f;
        public static Color32 StudioBg => Rgb(8, 5, 10);          // nền đen (trùng màu lớp chuyển cảnh)

        static float EaseOut(float p) { p = Mathf.Clamp01(p); float q = 1f - p; return 1f - q * q * q; }
        static float EaseOutBack(float p) { p = Mathf.Clamp01(p) - 1f; const float k = 1.9f; return 1f + (k + 1f) * p * p * p + k * p * p; }

        /// <summary>Vẽ logo tại thời điểm <paramref name="t"/> giây của hoạt cảnh (mặc định: đã vẽ xong).
        /// <paramref name="opaque"/> = false: nền trong suốt (trong game nền đen nằm riêng phía sau, tránh 2 lớp đen chồng nhau lộ ô vuông khi mờ đi).</summary>
        public static Canvas DrawStudioLogo(float t = 99f, Canvas s = null, bool opaque = true)
        {
            const int W = StudioW, H = StudioH, ex = 1;               // ex: lề trái của núi (pixel)
            s ??= new Canvas(W, H);
            Color32 bg = StudioBg;
            if (!opaque) bg.a = 0;                                     // chữ sáng dần từ trong suốt (Lerp cả kênh alpha)
            for (int i = 0; i < s.Px.Length; i++) s.Px[i] = bg;

            // ô chữ nhật theo đơn vị thiết kế → pixel (x lệch 2 để mọi bậc núi rơi đúng ô, bậc 8x16 → 6x12 pixel); dy: lệch dọc (pixel)
            int Px(int u) => Mathf.RoundToInt((u - 2) * 0.75f);
            int Py(int u) => Mathf.RoundToInt(u * 0.75f);
            void R(int x, int y, int w, int h, Color32 c, int dy = 0)
            {
                for (int py = Py(y); py < Py(y + h); py++)
                    for (int px = Px(x); px < Px(x + w); px++) s.Set(ex + px, py + dy, c);
            }
            // phần tử xuất hiện lúc t0, rơi từ trên xuống (dist pixel) trong dur giây; trả false khi chưa tới lúc
            bool Drop(float t0, float dur, int dist, out int dy)
            {
                dy = 0;
                if (t < t0) return false;
                dy = -Mathf.RoundToInt(dist * (1f - EaseOut((t - t0) / dur)));
                return true;
            }

            Color32 redL = Rgb(224, 82, 66), redD = Rgb(154, 37, 30), sideL = Rgb(169, 50, 41), sideD = Rgb(110, 30, 24);
            Color32 snowL = Rgb(248, 230, 227), snowD = Rgb(232, 199, 193), gold = Rgb(232, 178, 58), goldL = Rgb(255, 226, 140);
            Color32 white = Rgb(255, 255, 255);

            // 2 núi nhỏ hai bên: 5 bậc xếp từ dưới lên
            int[,] side = { { 148, 164, 6, 62 }, { 132, 148, 14, 62 }, { 116, 132, 22, 54 }, { 100, 116, 30, 46 }, { 84, 100, 30, 38 } };
            for (int k = 0; k < 5; k++)
            {
                if (!Drop(0.05f + k * 0.06f, 0.16f, 10, out int dy)) continue;
                int y0 = side[k, 0], y1 = side[k, 1], x0 = side[k, 2], x1 = side[k, 3];
                R(x0, y0, x1 - x0, y1 - y0, sideL, dy);
                R(180 - x1, y0, x1 - x0, y1 - y0, sideD, dy);        // bên phải: đối xứng qua giữa
            }
            // núi chính: 9 bậc, xếp từ bậc dưới cùng lên đỉnh; nửa trái sáng, nửa phải tối
            for (int k = 8; k >= 0; k--)
            {
                if (!Drop(0.12f + (8 - k) * 0.065f, 0.16f, 12, out int dy)) continue;
                int y = 20 + 16 * k, hw = 8 * (k + 1);
                R(90 - hw, y, hw, 16, redL, dy);
                R(90, y, hw, 16, redD, dy);
            }
            // tuyết phủ đỉnh
            if (Drop(0.78f, 0.18f, 10, out int sdy))
            {
                R(82, 20, 8, 16, snowL, sdy); R(74, 36, 16, 16, snowL, sdy); R(66, 52, 24, 8, snowL, sdy); R(74, 60, 8, 8, snowL, sdy);
                R(90, 20, 8, 16, snowD, sdy); R(90, 36, 16, 16, snowD, sdy); R(90, 52, 24, 8, snowD, sdy); R(90, 60, 8, 8, snowD, sdy);
            }
            // vương miện rơi từ trên xuống, nảy nhẹ
            const float CrownT = 0.95f, CrownDur = 0.32f;
            if (t >= CrownT)
            {
                int dy = -Mathf.RoundToInt(24f * (1f - EaseOutBack((t - CrownT) / CrownDur)));
                R(78, 12, 24, 6, gold, dy); R(78, 4, 4, 8, gold, dy); R(88, 0, 4, 12, gold, dy); R(98, 4, 4, 8, gold, dy);
            }
            // chữ O: chấm sáng → khối trắng → hình chữ O
            const float OT = 1.3f;
            if (t >= OT)
            {
                if (t < OT + 0.06f) R(86, 104, 8, 8, white);
                else if (t < OT + 0.12f) R(74, 92, 32, 32, white);
                else
                {
                    R(82, 92, 16, 32, white); R(74, 100, 32, 16, white);
                    R(82, 100, 8, 16, redL); R(90, 100, 8, 16, redD);
                }
            }

            // vệt sáng quét chéo qua núi (chỉ làm sáng phần đã vẽ, không đụng nền)
            const float ShineT = 2.25f, ShineDur = 0.45f;
            if (t >= ShineT && t < ShineT + ShineDur)
            {
                float b = Mathf.Lerp(-30f, W + 70f, (t - ShineT) / ShineDur);
                int yMax = Py(164);
                for (int y = 0; y < yMax; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float d = Mathf.Abs(x + y * 0.5f - b);
                        if (d > 5f) continue;
                        var c = s.Get(x, y);
                        if (c.r == bg.r && c.g == bg.g && c.b == bg.b) continue;
                        s.Set(x, y, Color32.Lerp(c, white, d < 2.5f ? 0.55f : 0.28f));
                    }
            }
            // lấp lánh cạnh vương miện khi vừa đáp xuống
            float sp = (t - (CrownT + CrownDur - 0.05f)) / 0.35f;
            if (sp > 0f && sp < 1f)
            {
                int r = Mathf.RoundToInt(Mathf.Sin(sp * Mathf.PI) * 3f), cx = ex + Px(106), cy = 4;
                s.Set(cx, cy, white);
                for (int i = 1; i <= r; i++)
                {
                    var c = i == 1 ? goldL : gold;
                    s.Set(cx - i, cy, c); s.Set(cx + i, cy, c); s.Set(cx, cy - i, c); s.Set(cx, cy + i, c);
                }
            }

            // chữ "Orostride": nét 2 ô, mỗi ô 2x2 pixel; từng chữ trồi lên và sáng dần, lần lượt từ trái sang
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
            Color32 ink = Rgb(232, 106, 90), inkD = Rgb(217, 153, 143);   // chữ sáng cho nổi trên nền đen
            int total = -1;
            foreach (var g in word) { int w = 0; foreach (var r in g) w = Mathf.Max(w, r.Length); total += w + 1; }
            int cxw = (W - total * 2) / 2, ty = 133;
            for (int li = 0; li < word.Length; li++)
            {
                var g = word[li];
                int w = 0; foreach (var r in g) w = Mathf.Max(w, r.Length);
                float p = (t - (1.5f + li * 0.07f)) / 0.2f;
                if (p >= 0f)
                {
                    int dy = Mathf.RoundToInt(6f * (1f - EaseOut(p)));          // trồi từ dưới lên
                    var c = Color32.Lerp(bg, ink, EaseOut(p));
                    for (int ry = 0; ry < g.Length; ry++)
                        for (int rx = 0; rx < g[ry].Length; rx++)
                            if (g[ry][rx] == '#')
                                for (int d = 0; d < 4; d++) s.Set(cxw + rx * 2 + (d & 1), ty + ry * 2 + (d >> 1) + dy, c);
                }
                cxw += (w + 1) * 2;
            }

            // "STUDIO": chữ 3x5, mỗi ô 2x2 pixel, giãn chữ rộng; sáng dần sau cùng
            string[][] studio =
            {
                new[] { "###", "#..", "###", "..#", "###" },
                new[] { "###", ".#.", ".#.", ".#.", ".#." },
                new[] { "#.#", "#.#", "#.#", "#.#", "###" },
                new[] { "##.", "#.#", "#.#", "#.#", "##." },
                new[] { "###", ".#.", ".#.", ".#.", "###" },
                new[] { "###", "#.#", "#.#", "#.#", "###" },
            };
            float sf = (t - 2.15f) / 0.4f;
            if (sf > 0f)
            {
                var c = Color32.Lerp(bg, inkD, EaseOut(sf));
                const int gap = 4;
                int sx = (W - (studio.Length * 6 + (studio.Length - 1) * gap)) / 2, sy = 157;
                foreach (var g in studio)
                {
                    for (int ry = 0; ry < 5; ry++)
                        for (int rx = 0; rx < 3; rx++)
                            if (g[ry][rx] == '#')
                                for (int d = 0; d < 4; d++) s.Set(sx + rx * 2 + (d & 1), sy + ry * 2 + (d >> 1), c);
                    sx += 6 + gap;
                }
            }
            return s;
        }

        /// <summary>Bản xem hoạt cảnh: các khung hình xếp thành lưới 4 cột (để kiểm tra không cần mở game).</summary>
        public static Canvas StudioAnimSheet()
        {
            float[] times = { 0.2f, 0.45f, 0.7f, 0.9f, 1.1f, 1.36f, 1.7f, 2.5f };
            const int cols = 4, gap = 4;
            int rows = (times.Length + cols - 1) / cols;
            var sheet = new Canvas(cols * (StudioW + gap) - gap, rows * (StudioH + gap) - gap);
            for (int i = 0; i < sheet.Px.Length; i++) sheet.Px[i] = Rgb(60, 60, 60);
            for (int i = 0; i < times.Length; i++)
                sheet.Blit(DrawStudioLogo(times[i]), (i % cols) * (StudioW + gap), (i / cols) * (StudioH + gap));
            return sheet;
        }
    }
}
