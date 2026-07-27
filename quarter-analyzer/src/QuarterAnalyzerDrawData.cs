 
using ShapezShifter.Kit;
using UnityEngine;

 
class QuarterAnalyzerDrawData : IQuarterAnalyzerDrawData
{
    public static BuildingDrawData CreateDrawData(string baseMeshPath)
    {
        Mesh baseMesh = FileMeshLoader.LoadSingleMeshFromFile(baseMeshPath);
        LOD6Mesh lodMesh = MeshLod.Create().AddLod0Mesh(baseMesh)
            .UseLod0AsLod1()
            .UseLod1AsLod2()
            .UseLod2AsLod3()
            .UseLod3AsLod4()
            .UseLod4AsLod5()
            .BuildLod6Mesh();

        return new BuildingDrawData(
            renderVoidBelow: false,
            [lodMesh, lodMesh, lodMesh],
            lodMesh,
            lodMesh,
            lodMesh.LODClose,
            new LODEmptyMesh(),
            BoundingBoxHelper.CreateBasicCollider(baseMesh),
            new QuarterAnalyzerDrawData(),
            false,
            null,
            false);
    }
}