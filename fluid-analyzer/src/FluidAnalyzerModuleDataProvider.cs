using System.Collections.Generic;
using Game.Core.Map.Simulation;

class FluidAnalyzerModuleDataProvider : SimulationBasedBuildingModuleDataProvider<FluidAnalyzerSimulation>
{
    public override IEnumerable<IHUDSidePanelModuleData> GetSimulationModules(
        BuildingModel building,
        ILocalizedSimulation localizedSimulation,
        FluidAnalyzerSimulation actualSimulation)
    {
        yield return new HUDSidePanelModuleFluidContainerContents.Data(
            actualSimulation.InputFluid, FluidUnit.Zero );
        yield return new HUDSidePanelModuleWireInfo.Data(
            "Output", actualSimulation.OutputConductor);
    }

}