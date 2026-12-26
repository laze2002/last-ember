using System;
using System.Collections.Generic;

namespace LastEmber.Simulation
{
    public readonly struct PathPoint
    {
        public readonly float X, Y;
        public PathPoint(float x, float y) { X = x; Y = y; }
    }

    // Two-unit cells with a one-unit margin around the visible obstacles.
    public static class Pathfinder
    {
        const int Columns = 60, Rows = 40;
        static int Index(int x, int y) => y * Columns + x;
        static PathPoint Center(int x, int y) => new PathPoint(-59 + x * 2, -39 + y * 2);
        static bool Inside(float x, float y, float cx, float cy, float w, float h) =>
            Math.Abs(x - cx) <= w / 2 + 1 && Math.Abs(y - cy) <= h / 2 + 1;

        public static bool Blocked(float x, float y, int seed)
        {
            if (x < -59 || x > 59 || y < -39 || y > 39) return true;
            // Buildings, train and trees; tracks and snow patches remain traversable.
            int[] shapes = { 6, 9, 12, 14, 15, 16, 17, 18, 19, 20, 21 };
            foreach (int i in shapes)
            {
                var s = Snowfield.Shapes[i];
                if (Inside(x, y, s.X, s.Y, s.Width, s.Height)) return true;
            }
            foreach (var site in Snowfield.GenerateResources(seed))
                if (Inside(x, y, site.X, site.Y, 2, 2)) return true;
            return false;
        }

        public static PathPoint[] Find(float startX, float startY, float goalX, float goalY, int seed)
        {
            int sx = (int)Math.Floor((startX + 60) / 2), sy = (int)Math.Floor((startY + 40) / 2);
            int gx = (int)Math.Floor((goalX + 60) / 2), gy = (int)Math.Floor((goalY + 40) / 2);
            if (sx < 0 || sx >= Columns || sy < 0 || sy >= Rows || gx < 0 || gx >= Columns || gy < 0 || gy >= Rows) return Array.Empty<PathPoint>();
            var blocked = new bool[Columns * Rows];
            for (int y = 0; y < Rows; y++) for (int x = 0; x < Columns; x++)
            { var p = Center(x, y); blocked[Index(x, y)] = Blocked(p.X, p.Y, seed); }
            int start = Index(sx, sy), goal = Index(gx, gy);
            if (blocked[start] || blocked[goal]) return Array.Empty<PathPoint>();
            var previous = new int[blocked.Length];
            for (int i = 0; i < previous.Length; i++) previous[i] = -1;
            var queue = new Queue<int>(); queue.Enqueue(start); previous[start] = start;
            // Four-way routes avoid diagonal corner cutting through obstacles.
            int[] dx = { 1, 0, -1, 0 }, dy = { 0, 1, 0, -1 };
            while (queue.Count > 0 && previous[goal] == -1)
            {
                int current = queue.Dequeue(), x = current % Columns, y = current / Columns;
                for (int d = 0; d < 4; d++)
                {
                    int nx = x + dx[d], ny = y + dy[d];
                    if (nx < 0 || nx >= Columns || ny < 0 || ny >= Rows) continue;
                    int next = Index(nx, ny);
                    if (blocked[next] || previous[next] != -1) continue;
                    previous[next] = current; queue.Enqueue(next);
                }
            }
            if (previous[goal] == -1) return Array.Empty<PathPoint>();
            var route = new List<PathPoint>();
            for (int at = goal; at != start; at = previous[at]) route.Add(Center(at % Columns, at / Columns));
            route.Reverse();
            return route.ToArray();
        }
    }
}
