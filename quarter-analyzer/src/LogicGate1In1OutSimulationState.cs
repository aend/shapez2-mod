
using Game.Content.Features.Signals;
using Game.Content.Features.Signals.Conductor;
using Game.Core.Serialization;
using Game.Core.Simulation;

[SyncableIdentifier("LogicGate1In1OutState")]
public class LogicGate1In1OutSimulationState : ISimulationState, ISyncable
{
    public readonly SignalConductorInputState InputConductorState = new SignalConductorInputState();

    public void Sync(ISerializationVisitor visitor)
    {
        if (visitor.Version < GameVersion.RemoveIslandConfigurations)
        {
            throw new OutdatedBlobSkipRemainingBytesException();
        }

        InputConductorState.Sync(visitor);
        if (visitor.Version < GameVersion.ChangeSignalConductorSerialization)
        {
            ISignal obj = NullSignal.Instance;
            visitor.Sync(ref obj);
        }
    }
}