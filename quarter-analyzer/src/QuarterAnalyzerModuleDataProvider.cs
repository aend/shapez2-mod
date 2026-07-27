using System.Collections.Generic;
using Game.Core.Map.Simulation;

class QuarterAnalyzerModuleDataProvider : SimulationBasedBuildingModuleDataProvider<QuarterAnalyzerSimulation>
{
    public override IEnumerable<IHUDSidePanelModuleData> GetSimulationModules(
        BuildingModel building,
        ILocalizedSimulation localizedSimulation,
        QuarterAnalyzerSimulation actualSimulation)
    {
        yield return new HUDSidePanelModuleWireInfo.Data(
            "Input", actualSimulation.InputConductor);
        yield return new HUDSidePanelModuleWireInfo.Data(
            "Output", actualSimulation.OutputConductor);
    }

}