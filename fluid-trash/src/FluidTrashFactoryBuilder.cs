using Core.Factory;
using ShapezShifter.Flow.Atomic;
using ShapezShifter.Hijack;

internal class FluidTrashFactoryBuilder : IBuildingSimulationFactoryBuilder<
FluidTrashSimulation, 
FluidTrashSimulationState, 
EmptyCustomSimulationConfiguration>
{
    public IFactory<FluidTrashSimulationState, FluidTrashSimulation> BuildFactory(SimulationSystemsDependencies dependencies, 
     out EmptyCustomSimulationConfiguration config)
    {
        config = new EmptyCustomSimulationConfiguration();
        return new FluidTrashSimulationFactory( );
    }
}
