class QuarterAnalyzerSimulationRenderer(IMapModel map)
    : StatelessBuildingSimulationRenderer<QuarterAnalyzerSimulation, IQuarterAnalyzerDrawData>(map);

interface IQuarterAnalyzerDrawData : IBuildingCustomDrawData;