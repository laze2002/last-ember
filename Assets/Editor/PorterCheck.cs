using System;
using LastEmber.Agents;
using LastEmber.Simulation;
using UnityEditor;
using UnityEngine;

namespace LastEmber.Editor
{
    public static class PorterCheck
    {
        [MenuItem("Tools/Last Ember/Check fuel transfer")]
        public static void Run()
        {
            var actor = new GameObject("Porter check") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var config = actor.AddComponent<PorterFactory>().Create();
                if (config.Goals.Count != 1 || config.Actions.Count != 2 || config.MultiSensors.Count != 1)
                    throw new InvalidOperationException("Incomplete porter configuration.");

                var depot = new FuelTransfer(1, 1);
                var porter = actor.AddComponent<FuelPorter>();
                porter.Assign(depot);
                var data = new PorterData { Porter = porter };
                new CollectCan().Complete(null, data);
                if (!porter.Carrier.Carrying || depot.Ready)
                    throw new InvalidOperationException("Pickup did not reserve a can.");
                new LoadCan().Complete(null, data);
                if (!depot.Ready || porter.Carrier.Carrying)
                    throw new InvalidOperationException("Delivery did not fill the tank.");
                Debug.Log("Porter configuration and fuel transfer passed.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(actor);
            }
        }
    }
}
