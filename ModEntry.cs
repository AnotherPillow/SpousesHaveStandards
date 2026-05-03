using System;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using HarmonyLib;

namespace SpousesHaveStandards
{
    internal sealed class ModEntry : Mod
    {
        public static string UniqueID = null!;
        
        public override void Entry(IModHelper helper)
        {
            ModEntry.UniqueID = this.ModManifest.UniqueID;
            ModPatches.monitor = this.Monitor;
            var harmony = new Harmony(ModEntry.UniqueID);

            harmony.Patch(
               original: AccessTools.Method(typeof(NPC), nameof(NPC.tryToReceiveActiveObject)),
               prefix: new HarmonyMethod(typeof(ModPatches), nameof(ModPatches.NPC_tryToReceiveActionObject_Prefix))
            );
            
            helper.Events.Content.AssetRequested += this.OnAssetRequested;
        }
        
        public void OnAssetRequested(object sender, AssetRequestedEventArgs e)
        {
            if (e.Name.IsEquivalentTo($"Mods/{ModEntry.UniqueID}/Standards"))
            {
                // key can be * or npc id
                Dictionary<string, Standard> standards = new()
                {
                    // ["Abigail"] = new Standard()
                    // {
                    //     Query = "!IS_HOST",
                    //     RejectionDialogueKey = "Strings\\StringsFromCSFiles:NPC.cs.4118"
                    // }
                };

                e.LoadFrom(() => standards, AssetLoadPriority.Exclusive);
            }
        }
    }
}
