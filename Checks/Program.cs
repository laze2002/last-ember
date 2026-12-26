using System;
using LastEmber.Simulation;

class Checks
{
    static void Expect(bool valid, string rule)
    {
        if (!valid) throw new Exception(rule);
        Console.WriteLine("PASS " + rule);
    }

    static void Main()
    {
        Expect(Snowfield.Shapes.Length > 10 && Snowfield.Shapes[0].Width == Snowfield.Width &&
               Snowfield.Shapes[0].Height == Snowfield.Height, "snowfield has a full-size ground and landmarks");
        Expect(Snowfield.Zoom(30, 1) == 27 && Snowfield.Zoom(10, 20) == 10 &&
               Snowfield.Zoom(40, -20) == 40, "camera zoom direction and limits");
        Expect(Snowfield.ClampCenter(100, 120, 30) == 30 &&
               Snowfield.ClampCenter(-100, 80, 10) == -30 &&
               Snowfield.ClampCenter(12, 80, 50) == 0, "camera stays within map or centers an oversized view");
        var resources = Snowfield.GenerateResources(Snowfield.DefaultSeed);
        var again = Snowfield.GenerateResources(Snowfield.DefaultSeed);
        var different = Snowfield.GenerateResources(Snowfield.DefaultSeed + 1);
        bool same = true, differs = false, valid = resources.Length == Snowfield.ResourceCount;
        for (int i = 0; i < resources.Length; i++)
        {
            var site = resources[i];
            same &= site.X == again[i].X && site.Y == again[i].Y && site.IsWood == again[i].IsWood;
            differs |= site.X != different[i].X || site.Y != different[i].Y || site.IsWood != different[i].IsWood;
            valid &= site.X >= -50 + i % 6 * 20 && site.X <= -42 + i % 6 * 20 &&
                     site.Y >= (i < 6 ? 23 : -34) && site.Y <= (i < 6 ? 31 : -26);
        }
        Expect(same && differs && valid, "seeded resources repeat, vary by seed and stay in separate map cells");
        var zero = Snowfield.GenerateResources(0);
        Expect(zero[0].X == -43 && zero[0].Y == 31 && zero[0].IsWood == false,
            "resource generator has a stable seed-zero reference");
        var path = Pathfinder.Find(-41, 9, -7, 9, Snowfield.DefaultSeed);
        bool clear = path.Length > 0;
        float px = -41, py = 9;
        foreach (var point in path)
        {
            clear &= !Pathfinder.Blocked(point.X, point.Y, Snowfield.DefaultSeed) &&
                     Math.Abs(point.X - px) + Math.Abs(point.Y - py) == 2;
            px = point.X; py = point.Y;
        }
        Expect(clear && px == -7 && py == 9 && path.Length > 17,
            "route goes around the station using clear adjacent cells");
        Expect(Pathfinder.Find(-1, 1, -24, 9, Snowfield.DefaultSeed).Length == 0 &&
               Pathfinder.Find(-1, 1, 100, 9, Snowfield.DefaultSeed).Length == 0,
            "blocked and out-of-map destinations are rejected");
        Expect(Pathfinder.Find(-1, 1, -1, 1, Snowfield.DefaultSeed).Length == 0,
            "destination in current cell requires no movement");
        var tank = new FuelTransfer(stock: 3, capacity: 2);
        var a = tank.AssignCarrier();
        var b = tank.AssignCarrier();
        var c = tank.AssignCarrier();
        Expect(a.Collect() && !a.Collect(), "one can per carrier");
        Expect(b.Collect() && !c.Collect(), "reserve the last tank slot at pickup");
        Expect(!tank.Ready && tank.InTransit == 2 && tank.Stock == 1, "carried fuel is not loaded");
        Expect(a.Unload(returnToStock: true) && !a.Unload(), "cancel returns fuel only once");
        Expect(c.Collect() && b.Unload() && c.Unload(), "replacement carrier completes delivery");
        Expect(tank.Ready && !a.CanCollect && tank.Stock == 1 && tank.InTransit == 0,
            "full tank leaves surplus at the depot");
        Expect(!new FuelTransfer(0, 1).AssignCarrier().Collect(), "empty depot blocks pickup");
        var run = new Evacuation();
        run.Advance(500, true);
        Expect(run.SecondsLeft == 1080, "pause preserves all 18 minutes");
        for (int flags = 0; flags < 7; flags++)
            Expect(!run.TryDepart((flags & 1) != 0, (flags & 2) != 0, (flags & 4) != 0, 6),
                "incomplete train blocked, readiness mask " + flags);
        Expect(!run.TryDepart(true, true, true, 0), "empty train blocked");
        run.Advance(1079, false);
        Expect(run.TryDepart(true, true, tank.Ready, 5), "last second departure");
        run.Advance(20, false);
        Expect(!run.TryDepart(true, true, true, 9) && run.Rescued == 5 &&
               run.Result == Outcome.Escaped, "final passenger count is frozen");
        foreach (int elapsed in new[] { 1080, 2000 })
        {
            var late = new Evacuation();
            late.Advance(elapsed, false);
            Expect(late.SecondsLeft == 0 && late.Result == Outcome.Lost &&
                !late.TryDepart(true, true, true, 6), "storm blocks departure at " + elapsed);
        }
    }
}
