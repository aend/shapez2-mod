using Core.Factory;
using Core.Logging ;
using System.Diagnostics.CodeAnalysis;

internal class QuarterAnalyzerSimulationFactory : IFactory<LogicGate1In1OutSimulationState, QuarterAnalyzerSimulation>
{
    readonly IShapeIdManager ShapeIdManager;
    readonly IShapeRegistry ShapeRegistry;

    public QuarterAnalyzerSimulationFactory( 
        [DisallowNull] IShapeRegistry shapeRegistry,
        [DisallowNull] IShapeIdManager shapeIdManager)
    {
        ShapeRegistry = shapeRegistry;
        ShapeIdManager = shapeIdManager ;
    }

    public QuarterAnalyzerSimulation Produce(LogicGate1In1OutSimulationState state)
    {
        return new QuarterAnalyzerSimulation(state,ShapeRegistry,ShapeIdManager);
    }
}