class FluidAnalyzerSimulationRenderer(IMapModel map)
    : StatelessBuildingSimulationRenderer<FluidAnalyzerSimulation, IFluidAnalyzerDrawData>(map);

interface IFluidAnalyzerDrawData : IBuildingCustomDrawData;