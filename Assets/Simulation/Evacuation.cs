using System;

namespace LastEmber.Simulation
{
    public enum Outcome { InProgress, Escaped, Lost }

    // The caller advances this clock in simulation seconds, never wall time.
    public sealed class Evacuation
    {
        public const int Deadline = 18 * 60;
        public int SecondsLeft { get; private set; } = Deadline;
        public Outcome Result { get; private set; }
        public int Rescued { get; private set; }

        public void Advance(int seconds, bool paused)
        {
            if (seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (paused || Result != Outcome.InProgress) return;
            SecondsLeft = Math.Max(0, SecondsLeft - seconds);
            if (SecondsLeft == 0) Result = Outcome.Lost;
        }

        public bool TryDepart(bool engineReady, bool radioReady, bool fueled, int aboard)
        {
            if (aboard < 0 || aboard > 12) throw new ArgumentOutOfRangeException(nameof(aboard));
            if (Result != Outcome.InProgress || !engineReady || !radioReady || !fueled || aboard == 0)
                return false;
            Rescued = aboard;
            Result = Outcome.Escaped;
            return true;
        }
    }
}
