using StardewModdingAPI;
using StardewValley;

namespace SpousesHaveStandards
{
    internal class ModPatches
    {
        public static IMonitor monitor = null!;

        internal static bool NPC_tryToReceiveActionObject_Prefix(Farmer who, bool probe, NPC __instance)
        {
            try
            {
                if (who.ActiveObject != null &&
                    __instance.Name != null &&
                    who.ActiveObject.QualifiedItemId == "(O)460" && // mermaid pendant
                    __instance.CanReceiveGifts() &&
                    !probe)
                {
                    IDictionary<string, Standard> standards =
                        Game1.content.Load<IDictionary<string, Standard>>($"Mods/{ModEntry.UniqueID}/Standards");

                    monitor.Log("loaded standards for " + standards.Count + " npcs");

                    Standard? standardGeneric = null; // to prevent the second being accessed without being defined
                    if (standards.TryGetValue(__instance.Name, out var standardSpecific) ||
                        standards.TryGetValue("*", out standardGeneric))
                    {
                        Standard standard =
                            standardSpecific ?? standardGeneric ?? throw new InvalidOperationException();

                        // invert so if it returns false they'll reject
                        if (!GameStateQuery.CheckConditions(standard.Query))
                        {
                            __instance.CurrentDialogue.Push(
                                new Dialogue(__instance,
                                    string.IsNullOrEmpty(standard.RejectionDialogueKey)
                                        ? "Strings\\StringsFromCSFiles:NPC.cs.3972"
                                        : standard.RejectionDialogueKey)
                            );

                            Game1.drawDialogue(__instance);
                            return false;
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                monitor.Log($"Failed in {nameof(NPC_tryToReceiveActionObject_Prefix)}:\n{ex}", LogLevel.Error);
            }
            
            return true; // runs original
        }
    }
}