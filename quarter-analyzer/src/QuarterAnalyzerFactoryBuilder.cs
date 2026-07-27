using Core.Factory;
using ShapezShifter.Flow.Atomic;
using ShapezShifter.Hijack;

internal class QuarterAnalyzerFactoryBuilder : IBuildingSimulationFactoryBuilder<
QuarterAnalyzerSimulation, 
LogicGate1In1OutSimulationState, 
EmptyCustomSimulationConfiguration>
{
    public IFactory<LogicGate1In1OutSimulationState, QuarterAnalyzerSimulation> BuildFactory(SimulationSystemsDependencies dependencies, 
     out EmptyCustomSimulationConfiguration config)
    {
        config = new EmptyCustomSimulationConfiguration();
        return new QuarterAnalyzerSimulationFactory( dependencies.ShapeRegistry ,  dependencies.ShapeIdManager );
    }
}
