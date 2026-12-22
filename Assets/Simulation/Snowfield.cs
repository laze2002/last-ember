using System;

namespace LastEmber.Simulation
{
    public readonly struct SnowShape
    {
        public readonly float X, Y, Width, Height;
        public readonly string Color;
        public SnowShape(float x, float y, float width, float height, string color)
        { X = x; Y = y; Width = width; Height = height; Color = color; }
    }

    public readonly struct ResourceSite
    {
        public readonly int X, Y;
        public readonly bool IsWood;
        public ResourceSite(int x, int y, bool isWood) { X = x; Y = y; IsWood = isWood; }
    }

    // Coordinates are centered on the map, in world units. Later shapes overlay earlier ones.
    public static class Snowfield
    {
        public const float Width = 120, Height = 80;
        public const float MinZoom = 10, MaxZoom = 40, InitialZoom = 30;
        public static readonly SnowShape[] Shapes = {
            new SnowShape(0, 0, 120, 80, "#dce9e9"),
            new SnowShape(-33, 25, 40, 12, "#e8f2f0"),
            new SnowShape(35, -25, 43, 13, "#e8f2f0"),
            new SnowShape(0, -7, 120, 12, "#c4d5d5"),
            new SnowShape(0, -9, 120, 0.7f, "#778f95"),
            new SnowShape(0, -5, 120, 0.7f, "#778f95"),
            new SnowShape(-24, 9, 22, 14, "#8caaa9"),
            new SnowShape(-24, 10, 24, 10, "#577b80"),
            new SnowShape(-24, 14, 24, 2, "#f4f7ef"),
            new SnowShape(6, 10, 14, 12, "#a6b8af"),
            new SnowShape(6, 13, 16, 7, "#6b8988"),
            new SnowShape(6, 16, 16, 1.5f, "#f4f7ef"),
            new SnowShape(28, -7, 25, 6, "#566f75"),
            new SnowShape(28, -5, 25, 1.5f, "#f0f5ef"),
            new SnowShape(14, -7, 5, 6, "#bd8062"),
            new SnowShape(-48, 25, 5, 5, "#71928d"),
            new SnowShape(-39, 31, 4, 4, "#71928d"),
            new SnowShape(40, 27, 6, 6, "#71928d"),
            new SnowShape(49, 20, 4, 4, "#71928d"),
            new SnowShape(-46, -27, 6, 6, "#71928d"),
            new SnowShape(-36, -31, 4, 4, "#71928d"),
            new SnowShape(48, -28, 5, 5, "#71928d")
        };

        public const int DefaultSeed = 12345;
        public const int ResourceCount = 12;

        // Fixed-width arithmetic keeps layouts independent of runtime and Unity random state.
        public static ResourceSite[] GenerateResources(int seed)
        {
            var result = new ResourceSite[ResourceCount];
            uint state = unchecked((uint)seed);
            for (int i = 0; i < result.Length; i++)
            {
                // One site per cell, in two bands clear of the station and railway.
                int column = i % 6, row = i / 6;
                int x = -50 + column * 20 + (int)(Next(ref state) % 9);
                int y = (row == 0 ? 23 : -34) + (int)(Next(ref state) % 9);
                bool isWood = (Next(ref state) & 1) == 0;
                result[i] = new ResourceSite(x, y, isWood);
            }
            return result;
        }

        static uint Next(ref uint state)
        {
            state = unchecked(state * 1664525u + 1013904223u);
            return state;
        }

        public static float Zoom(float current, float wheel) => Math.Max(MinZoom, Math.Min(MaxZoom, current - wheel * 3));
        public static float ClampCenter(float center, float mapSize, float halfView)
        {
            float limit = Math.Max(0, mapSize / 2 - halfView);
            return Math.Max(-limit, Math.Min(limit, center));
        }
    }
}
