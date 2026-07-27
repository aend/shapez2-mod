class FluidTrashSimulationRenderer(IMapModel map)
    : StatelessBuildingSimulationRenderer<FluidTrashSimulation, IFluidTrashDrawData>(map);

interface IFluidTrashDrawData : IBuildingCustomDrawData;