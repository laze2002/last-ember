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
