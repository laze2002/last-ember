using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;

namespace LastEmber.Agents
{
    public sealed class PorterFactory : AgentTypeFactoryBase
    {
        public override IAgentTypeConfig Create()
        {
            var builder = CreateBuilder("Porter");
            var loading = builder.CreateCapability("Fuel transfer");
            loading.AddMultiSensor<FuelSensors>();
            loading.AddGoal<FuelTrain>()
                .AddCondition<TankFull>(Comparison.GreaterThanOrEqual, 1);
            loading.AddAction<CollectCan>()
                .AddCondition<PickupAvailable>(Comparison.GreaterThanOrEqual, 1)
                .AddEffect<HasCan>(EffectType.Increase)
                .SetRequiresTarget(false);
            loading.AddAction<LoadCan>()
                .AddCondition<HasCan>(Comparison.GreaterThanOrEqual, 1)
                .AddEffect<HasCan>(EffectType.Decrease)
                .AddEffect<TankFull>(EffectType.Increase)
                .SetRequiresTarget(false);
            return builder.Build();
        }
    }
}
