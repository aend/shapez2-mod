
using Game.Content.Features.Signals;
using Game.Core.Serialization;
using Game.Core.Simulation;

[SyncableIdentifier("FluidTrashSimulationState")]
public class FluidTrashSimulationState : ISimulationState
{
    public readonly FluidContainerState  InputFluidState = new();
    
    //FluidPortReceiverDisabledState;
    //FluidContainerState;

    public void Sync(ISerializationVisitor visitor)
    {
        InputFluidState.Sync(visitor);
        FluidUnit obj = FluidUnit.Zero;
        visitor.Sync(ref obj);
    }
}