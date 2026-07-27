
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
using Renderer = FluidTrashSimulationRenderer;
using Simulation = FluidTrashSimulation;
using IRendererData = IFluidTrashDrawData;
using RendererData = FluidTrashDrawData;

[UsedImplicitly]
public partial class FluidTrashMod : IMod
{
    public FluidTrashMod(ILogger logger)
    {
        logger.Info?.Log("FluidTrash Mod Init");

        BuildingDefinitionGroupId groupId = new("FluidTrashGroup");
        BuildingDefinitionId definitionId = new("FluidTrash");

        string titleId = "building-variant.fluid-trash.title";
        string titleDescription = "building-variant.fluid-trash.description";

        ModFolderLocator modResourcesLocator = ModDirectoryLocator.CreateLocator<FluidTrashMod>().SubLocator("Resources");
        //using var assetBundleHelper = AssetBundleHelper.CreateForAssetBundleEmbeddedWithMod<FluidTrashMod>("Resources/FluidTrash");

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
            //.AddWireOutput(WireConnectorConfig.CustomOutput(TileDirection.North ))// bottom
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
            .WithSimulation(new FluidTrashFactoryBuilder(), logger )
            .WithCustomModules(new FluidTrashModuleDataProvider())
            .WithoutPrediction()
            .Build();
    
    }

    public void Dispose()
    {
    }
    
}
