using Core.Factory;

class FluidAnalyzerSimulationFactory : IFactory<FluidAnalyzerSimulationState, FluidAnalyzerSimulation>
{
    public FluidAnalyzerSimulation Produce(FluidAnalyzerSimulationState state)
    {
        return new FluidAnalyzerSimulation(state);
    }
}