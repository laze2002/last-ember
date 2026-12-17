using LastEmber.Simulation;
using UnityEngine;

namespace LastEmber.Agents
{
    public sealed class FuelPorter : MonoBehaviour
    {
        public FuelTransfer Station { get; private set; }
        public FuelTransfer.Carrier Carrier { get; private set; }

        public void Assign(FuelTransfer station)
        {
            Carrier?.Unload(returnToStock: true);
            Station = station;
            Carrier = station?.AssignCarrier();
        }

        private void OnDisable() => Assign(null);
    }
}
