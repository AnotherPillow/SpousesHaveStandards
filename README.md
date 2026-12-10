# Spouses Have Standards

A small mod to make spouses have extra requirements before accepting a mermaid pendant

## Usage

### Players

Download it from [nexus](https://nexusmods.com/stardewvalley/mods/45772) and install a mod that uses it and then try to marry that person. SHS shouldn't do anything on its own for players!

### Modders

An example mod that can be referenced is [BarnGate](https://www.nexusmods.com/stardewvalley/mods/45773)

Patch `Mods/Pillow.SpousesHaveStandards/Standards` to add a key with either your npc id (e.g. `Sebastian` or `VoidWitchCult.CP.TheFishmongerNPC_TheFishmonger`), to target a specific NPC or a asterisk (`*`) to target all NPCs.

Add the key(s):
- `Query` (required): A [GSQ](https://stardewvalleywiki.com/Modding:Game_state_queries) - if it evaluates to true, the marriage will be accepted (providing other conditions are met). If it's false the offer will be rejected with the message specified in `RejectionDialogueKey`
- `RejectionDialogueKey`: the path to a string for a custom reject message, otherwise will use `Strings\\StringsFromCSFiles:NPC.cs.3972` (`"Oh!! ... $l #$b#@... I'm sorry, but no. I won't marry you right now.$s"` in english). e.g. `"Mods\\{{ModID}}\\dialogue:reject"` (for barngate) 

For example, (from BarnGate, CC-BY-4.0)
```
{
    "Action": "EditData",
    "Target": "Mods/Pillow.SpousesHaveStandards/Standards",
    "Entries": {
        "*": {
            "Query": "BUILDINGS_CONSTRUCTED All \"Deluxe Barn\" 1",
            "RejectionDialogueKey": "Mods\\{{ModID}}\\dialogue:reject"
        }
    }
}
```
