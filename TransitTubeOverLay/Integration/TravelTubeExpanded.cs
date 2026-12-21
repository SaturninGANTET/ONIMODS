using HarmonyLib;
using TransitTubeOverlay.Patches;

namespace TransitTubeOverlay.Integration
{
    public static class TravelTubesExpanded
    {
        public static void Patch(Harmony harmony)
        {
            // TODO if I ever need to edit this file again :
            // fetch custom building automatically without relying on hardcoded strings
            BuildingDef_CreateBuildingDef_PatchHelper.PatchViewMode(harmony, "TravelTubesExpanded.TravelTubeBunkerWallBridgeConfig");
            BuildingDef_CreateBuildingDef_PatchHelper.PatchViewMode(harmony, "TravelTubesExpanded.TravelTubeFirePoleBridgeConfig");
            BuildingDef_CreateBuildingDef_PatchHelper.PatchViewMode(harmony, "TravelTubesExpanded.TravelTubeInsulatedWallBridgeConfig");
            BuildingDef_CreateBuildingDef_PatchHelper.PatchViewMode(harmony, "TravelTubesExpanded.TravelTubeLadderBridgeConfig");
            BuildingDef_CreateBuildingDef_PatchHelper.PatchViewMode(harmony, "TravelTubesExpanded.TravelTubeCrossBridgeConfig");
            BuildingDef_CreateBuildingDef_PatchHelper.PatchViewMode(harmony, "TravelTubesExpanded.TravelTubeDoorConfig");
            BuildingDef_CreateBuildingDef_PatchHelper.PatchViewMode(harmony, "TravelTubesExpanded.TravelTubeRibbedFirePoleBridgeConfig");

            TransitTubeOverlay.TargetIDs.Add(new Tag("TravelTubeBunkerWallBridge"));
            TransitTubeOverlay.TargetIDs.Add(new Tag("TravelTubeFirePoleBridge"));
            TransitTubeOverlay.TargetIDs.Add(new Tag("TravelTubeInsulatedWallBridge"));
            TransitTubeOverlay.TargetIDs.Add(new Tag("TravelTubeLadderBridge"));
            TransitTubeOverlay.TargetIDs.Add(new Tag("TravelTubeCrossBridge"));
            TransitTubeOverlay.TargetIDs.Add(new Tag("TravelTubeDoor"));
            TransitTubeOverlay.TargetIDs.Add(new Tag("TravelTubeRibbedFirePoleBridge"));

            Debug.Log("[TransitTubeOverlay] TravelTubesExpanded detected -> custom buildings patched");
        }
    }
}
