using System.Collections.Generic;
using Game.Core.Map.Simulation;

class FluidTrashModuleDataProvider : SimulationBasedBuildingModuleDataProvider<FluidTrashSimulation>
{
    public override IEnumerable<IHUDSidePanelModuleData> GetSimulationModules(
        BuildingModel building,
        ILocalizedSimulation localizedSimulation,
        FluidTrashSimulation actualSimulation)
    {
        yield return new HUDSidePanelModuleFluidContainerContents.Data(
            actualSimulation.InputFluid, FluidUnit.Zero );
    }

}