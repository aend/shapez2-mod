using Core.Factory;
using ShapezShifter.Flow.Atomic;
using ShapezShifter.Hijack;

internal class FluidAnalyzerFactoryBuilder : IBuildingSimulationFactoryBuilder<
FluidAnalyzerSimulation, 
FluidAnalyzerSimulationState, 
EmptyCustomSimulationConfiguration>
{
    public IFactory<FluidAnalyzerSimulationState, FluidAnalyzerSimulation> BuildFactory(SimulationSystemsDependencies dependencies, 
     out EmptyCustomSimulationConfiguration config)
    {
        config = new EmptyCustomSimulationConfiguration();
        return new FluidAnalyzerSimulationFactory( );
    }
}
