namespace SpousesHaveStandards;

public class Standard
{
    /// <summary>
    /// GSQ. If it's false they'll reject the player
    /// </summary>
    public string Query { get; set; } = "";
    /// <summary>
    /// Optional. If unspecified will default to vanilla generic rejection (Strings\\StringsFromCSFiles:NPC.cs.3972)
    /// </summary>
    public string? RejectionDialogueKey { get; set; } = null;
}