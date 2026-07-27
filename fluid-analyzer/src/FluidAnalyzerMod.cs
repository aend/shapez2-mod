
using Core.Localization;
using Game.Core.Content.Buildings;
using JetBrains.Annotations;
using ShapezShifter.Flow;
using ShapezShifter.Flow.Atomic;
using ShapezShifter.Flow.Research;
using ShapezShifter.Flow.Toolbar;
using ShapezShifter.Kit;
using ShapezShifter.Textures;
using ILogger = Core.Logging.ILogger;
using Renderer = FluidAnalyzerSimulationRenderer;
using Simulation = FluidAnalyzerSimulation;
using IRendererData = IFluidAnalyzerDrawData;
using RendererData = FluidAnalyzerDrawData;

[UsedImplicitly]
public partial class FluidAnalyzerMod : IMod
{
    public FluidAnalyzerMod(ILogger logger)
    {
        logger.Info?.Log("FluidAnalyzer Mod Init");

        BuildingDefinitionGroupId groupId = new("FluidAnalyzerGroup");
        BuildingDefinitionId definitionId = new("FluidAnalyzer");

        string titleId = "building-variant.fluid-analyzer.title";
        string titleDescription = "building-variant.fluid-analyzer.description";

        ModFolderLocator modResourcesLocator = ModDirectoryLocator.CreateLocator<FluidAnalyzerMod>().SubLocator("Resources");
        //using var assetBundleHelper = AssetBundleHelper.CreateForAssetBundleEmbeddedWithMod<FluidAnalyzerMod>("Resources/FluidAnalyzer");

        string iconPath = modResourcesLocator.SubPath("icon.png");
        string baseMeshPath = modResourcesLocator.SubPath("mesh.fbx");

        IBuildingGroupBuilder bldingGroup = BuildingGroup.Create(groupId)
            .WithTitle(titleId.T())
            .WithDescription(titleDescription.T())
            // res is the mod resource locator. If you used my project generator, it should already be there
            .WithIcon(FileTextureLoader.LoadTextureAsSprite(iconPath, out _))
            // if the building transports items/fluids, use AsTransportableBuilding()
            .AsNonTransportableBuilding()
            .WithPreferredPlacement(DefaultPreferredPlacementMode.Single)
            .AutoConnected();

        IBuildingConnectorData connectorData = BuildingConnectors.SingleTile()
            .AddFluidInput(FluidConnectorConfig.CustomInput(TileDirection.South ))// top
            .AddWireOutput(WireConnectorConfig.CustomOutput(TileDirection.North ))// bottom
            .Build();

        IBuildingBuilder blding = Building.Create(definitionId)
            .WithConnectorData(connectorData)
            .DynamicallyRendering<Renderer, Simulation, IRendererData>(new RendererData())
            .WithStaticDrawData(RendererData.CreateDrawData(baseMeshPath))
            //.WithStaticDrawData(CreateDrawData(modResourcesLocator))
            .WithoutSound()
            .WithoutSimulationConfiguration()
            .WithoutEfficiencyData();
            //IToolbarDataRewirer;

        //0-index toolbar2(signal) > menu3 (signal producer) > last button > after
        var signalMenu = ToolbarElementLocator.Root().ChildAt(2);
        AtomicBuildings.Extend()
            .AllScenarios()
            .WithBuilding(blding, bldingGroup)
            .UnlockedAtMilestone(new ByIndexMilestoneSelector(2))
            .WithDefaultPlacement()
            .InToolbar(signalMenu.ChildAt(4).ChildAt(^1).InsertAfter()) 
            .WithSimulation(new FluidAnalyzerFactoryBuilder(), logger )
            .WithCustomModules(new FluidAnalyzerModuleDataProvider())
            .WithoutPrediction()
            .Build();
    
    }

    public void Dispose()
    {
    }
    
}
