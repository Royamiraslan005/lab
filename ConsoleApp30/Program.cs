//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Program
//{
//    static void Main()
//    {
//        // Başlanğıc və hədəf vəziyyətlər
//        int[,] start = { { 1, 2, 3 }, { 4, 0, 6 }, { 7, 5, 8 } };
//        int[,] goal = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 0 } };

//        // Açıq siyahı (baxılacaq vəziyyətlər)
//        var open = new List<(int[,] board, int g, int h)>();
//        open.Add((start, 0, Heuristic(start, goal)));

//        while (open.Any())
//        {
//            // f = g + h ən kiçik olan vəziyyəti seç
//            var cur = open.OrderBy(x => x.g + x.h).First();
//            open.Remove(cur);

//            if (Same(cur.board, goal)) { Print(cur.board); return; }

//            foreach (var next in Neighbors(cur.board))
//                open.Add((next, cur.g + 1, Heuristic(next, goal)));
//        }
//    }

//    // Heuristic: səhv yerdə olan ədədlərin sayı
//    static int Heuristic(int[,] b, int[,] g)
//    {
//        int h = 0;
//        for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++)
//                if (b[i, j] != 0 && b[i, j] != g[i, j]) h++;
//        return h;
//    }

//    // Boş yerin hərəkət etdiyi yeni vəziyyətlər
//    static IEnumerable<int[,]> Neighbors(int[,] b)
//    {
//        (int x, int y) = FindZero(b);
//        foreach (var (dx, dy) in new (int, int)[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
//        {
//            int nx = x + dx, ny = y + dy;
//            if (nx >= 0 && ny >= 0 && nx < 3 && ny < 3)
//            {
//                int[,] n = (int[,])b.Clone();
//                (n[x, y], n[nx, ny]) = (n[nx, ny], n[x, y]);
//                yield return n;
//            }
//        }
//    }

//    static (int, int) FindZero(int[,] b) { for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) if (b[i, j] == 0) return (i, j); return (0, 0); }
//    static bool Same(int[,] a, int[,] b) { for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) if (a[i, j] != b[i, j]) return false; return true; }
//    static void Print(int[,] b) { for (int i = 0; i < 3; i++) { for (int j = 0; j < 3; j++) Console.Write(b[i, j] + " "); Console.WriteLine(); } }
//}


using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Başlanğıc və hədəf vəziyyətləri (0 boş xanadır)
        int[,] start = { { 1, 2, 3 }, { 4, 0, 6 }, { 7, 5, 8 } };
        int[,] goal = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 0 } };

        // Növbə (Queue) - genişinə axtarış üçün istifadə olunur
        var queue = new Queue<int[,]>();

        // Artıq baxılmış vəziyyətləri saxlamaq üçün (təkrarı önləmək)
        var visited = new HashSet<string>();

        // Başlanğıc vəziyyəti növbəyə əlavə edirik
        queue.Enqueue(start);

        // Növbə boşalana qədər döngü davam edir
        while (queue.Count > 0)
        {
            // Növbədən ilk lövhəni çıxarırıq (ilk girən, ilk çıxır)
            var cur = queue.Dequeue();

            // Əgər tapmacanı həll etmişiksə (yəni hədəf vəziyyət tapılıbsa)
            if (Same(cur, goal))
            {
                Console.WriteLine("✅ Hədəf tapıldı (BFS)");
                Print(cur); // Lövhəni ekrana çap et
                return; // Proqramı bitir
            }

            // Lövhəni unikal açara çeviririk (təkrar baxmamaq üçün)
            string key = Key(cur);

            // Əgər bu lövhəyə daha əvvəl baxmışıqsa, keç
            if (visited.Contains(key)) continue;

            // Mövcud vəziyyəti baxılmış kimi qeyd edirik
            visited.Add(key);

            // Boş xananın (0) hərəkət etdiyi yeni lövhələri tapırıq
            foreach (var next in Neighbors(cur))
                queue.Enqueue(next); // Yeni lövhələri növbəyə əlavə edirik
        }

        Console.WriteLine("❌ Hədəf tapılmadı."); // Əgər tapılmasa
    }

    // Boş xananın (0) hərəkət etdiyi yeni vəziyyətləri qaytarır
    static IEnumerable<int[,]> Neighbors(int[,] b)
    {
        (int x, int y) = FindZero(b); // 0-ın yerini tapırıq
        // 4 istiqamət: aşağı, yuxarı, sağ, sol
        foreach (var (dx, dy) in new (int, int)[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
        {
            int nx = x + dx, ny = y + dy; // yeni koordinatlar
            if (nx >= 0 && ny >= 0 && nx < 3 && ny < 3) // lövhə daxilində qalırsa
            {
                int[,] n = (int[,])b.Clone(); // lövhəni kopyalayırıq
                (n[x, y], n[nx, ny]) = (n[nx, ny], n[x, y]); // 0 ilə qonşunu dəyişirik
                yield return n; // yeni lövhəni geri qaytarırıq
            }
        }
    }

    // Lövhədə 0-ın yerini tapır
    static (int, int) FindZero(int[,] b)
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (b[i, j] == 0) return (i, j);
        return (0, 0);
    }

    // Lövhəni string şəklinə çevirir (təkrarı önləmək üçün)
    static string Key(int[,] b) => string.Join(",", b.Cast<int>());

    // İki lövhəni müqayisə edir (eynidirsə true qaytarır)
    static bool Same(int[,] a, int[,] b)
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (a[i, j] != b[i, j]) return false;
        return true;
    }

    // Lövhəni ekrana 3x3 şəklində çap edir
    static void Print(int[,] b)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
                Console.Write(b[i, j] + " ");
            Console.WriteLine();
        }
    }
}
