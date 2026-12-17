using System;

namespace LastEmber.Simulation
{
    // A single loading station. Every carrier shares the same stock and train tank.
    public sealed class FuelTransfer
    {
        public sealed class Carrier
        {
            private readonly FuelTransfer station;
            internal Carrier(FuelTransfer station) => this.station = station;

            public bool Carrying { get; private set; }
            public bool CanCollect => !Carrying && station.Stock > 0 && station.Unclaimed > 0;

            public bool Collect()
            {
                if (!CanCollect) return false;
                station.Stock--;
                station.InTransit++;
                Carrying = true;
                return true;
            }

            public bool Unload(bool returnToStock = false)
            {
                if (!Carrying) return false;
                Carrying = false;
                station.InTransit--;
                if (returnToStock) station.Stock++;
                else station.Loaded++;
                return true;
            }
        }

        public int Stock { get; private set; }
        public int InTransit { get; private set; }
        public int Loaded { get; private set; }
        public int Capacity { get; }
        public bool Ready => Loaded == Capacity;
        private int Unclaimed => Capacity - Loaded - InTransit;

        public FuelTransfer(int stock, int capacity)
        {
            if (stock < 0) throw new ArgumentOutOfRangeException(nameof(stock));
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            Stock = stock;
            Capacity = capacity;
        }

        public Carrier AssignCarrier() => new Carrier(this);
    }
}
