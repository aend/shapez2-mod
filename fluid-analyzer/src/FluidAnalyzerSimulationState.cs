
using Game.Content.Features.Signals;
using Game.Core.Serialization;
using Game.Core.Simulation;

[SyncableIdentifier("FluidAnalyzerSimulationState")]
public class FluidAnalyzerSimulationState : ISimulationState
{
    public readonly FluidContainerState  InputFluidState = new();
    
    //FluidPortReceiverDisabledState;
    //FluidContainerState;

    public void Sync(ISerializationVisitor visitor)
    {
        if (visitor.Version < GameVersion.RemoveIslandConfigurations)
        {
            throw new OutdatedBlobSkipRemainingBytesException();
        }

        InputFluidState.Sync(visitor);
        if (visitor.Version < GameVersion.ChangeSignalConductorSerialization)
        {
            ISignal obj = NullSignal.Instance;
            visitor.Sync(ref obj);
        }
    }
}