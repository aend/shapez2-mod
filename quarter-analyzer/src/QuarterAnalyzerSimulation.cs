using Game.Content.Features.Signals;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Core.Logging ;
using System.Linq;

public class QuarterAnalyzerSimulation : LogicGate1In1OutSimulation  {

    readonly IShapeIdManager ShapeIdManager;
    readonly IShapeRegistry ShapeRegistry;

    public QuarterAnalyzerSimulation(LogicGate1In1OutSimulationState  state
        , [DisallowNull] IShapeRegistry shapeRegistry
        , [DisallowNull] IShapeIdManager shapeIdManager) : base(state)
    {
        ShapeIdManager = shapeIdManager;
        ShapeRegistry = shapeRegistry;
    }

    public override ISignal ComputeOutputSignal(ISignal a)
    {
        if (a is BeltItemSignal signal)
        {
            IBeltItem item = signal.Value ;
            ShapeDefinition definition = ((ShapeItem)item).Definition;

            ShapeLogic.UnfoldResult unfolded = ShapeLogic.Unfold(definition.Layers);
            List<ShapePartReference> quarter = [.. unfolded.References.Where(reference => reference.PartIndex == 0)];
            ShapeId sid =  ShapeLogic.FoldAndConvert( quarter, definition.PartCount , ShapeIdManager );
            ShapeItem outItem = ShapeRegistry.GetItem(sid);

            return BeltItemSignal.From( outItem );
        }
        return NullSignal.Instance;
    }
    
}
