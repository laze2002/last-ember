using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;

namespace LastEmber.Agents
{
    public class FuelTrain : GoalBase { }
    public class TankFull : WorldKeyBase { }
    public class HasCan : WorldKeyBase { }
    public class PickupAvailable : WorldKeyBase { }

    public class FuelSensors : MultiSensorBase
    {
        public FuelSensors()
        {
            AddLocalWorldSensor<TankFull>((agent, refs) =>
                refs.GetCachedComponent<FuelPorter>().Station?.Ready == true ? 1 : 0);
            AddLocalWorldSensor<HasCan>((agent, refs) =>
                refs.GetCachedComponent<FuelPorter>().Carrier?.Carrying == true ? 1 : 0);
            AddLocalWorldSensor<PickupAvailable>((agent, refs) =>
                refs.GetCachedComponent<FuelPorter>().Carrier?.CanCollect == true ? 1 : 0);
        }

        public override void Created() { }
        public override void Update() { }
    }

    public class PorterData : IActionData
    {
        public ITarget Target { get; set; }
        [GetComponent] public FuelPorter Porter { get; set; }
    }

    public class CollectCan : GoapActionBase<PorterData>
    {
        public override IActionRunState Perform(IMonoAgent agent, PorterData data, IActionContext context)
            => ActionRunState.WaitThenComplete(1f);

        public override void Complete(IMonoAgent agent, PorterData data)
            => data.Porter.Carrier?.Collect();
    }

    public class LoadCan : GoapActionBase<PorterData>
    {
        public override IActionRunState Perform(IMonoAgent agent, PorterData data, IActionContext context)
            => ActionRunState.WaitThenComplete(2f);

        public override void Complete(IMonoAgent agent, PorterData data)
            => data.Porter.Carrier?.Unload();
    }
}
