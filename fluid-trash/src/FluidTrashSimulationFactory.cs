using Core.Factory;

class FluidTrashSimulationFactory : IFactory<FluidTrashSimulationState, FluidTrashSimulation>
{
    public FluidTrashSimulation Produce(FluidTrashSimulationState state)
    {
        return new FluidTrashSimulation(state);
    }
}