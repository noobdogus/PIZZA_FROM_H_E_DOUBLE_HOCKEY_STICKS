(open in notepad for better readability)
WELCOME TO PIZZA FROM H E DOUBLE HOCKEY STICKS!

This build is running in Visual Studio Code 1.105.1
It requires the following extensions for VS Code: C# Dev Kit (Microsoft), .NET Install Tool / .NET Runtime, NuGet Gallery

To run the game simply type the following in a new console:

dotnet build

dotnet run

PIZZA FROM H E DOUBLE HOCKEY STICKS is my narrative ASCII dungeon crawler where the player unexpectedly finds themselves in the Underworld for a J O B interview?? The player is pressured into becoming a pizza delivery employee for Satan's Underground Pizza Joint, the best pizza in all the Nine Circles of hell. The game blends humor, storytelling, dungeon exploration, and light RPG mechanics. Players navigate a grid-based map, collect items, avoid traps, fight enemies, interact with NPCs, and ultimately must deliver enough pizzas to escape the Underworld with their soul.

Currently, this version of the game includes a typewriter-style dialogue intro, an interactive NPC system, procedural trap generation, a simple combat loop, deliverable items, a craftable item, and a full 3×3, 5x5, and 10x10 dungeon grid for a combined total of 3 stages in progressing difficulty. There is also colored text and detailed ASCII art (but I plan to implement more in the future) to reinforce the atmosphere and guide the player through the experience. Audio is handled through an NAudio-based system to play a background track that I actually composed myself entirely. I can provide more info on this at the bottom of the readme.txt.

This updated version adds a LOT of new functionality and gameplay improvements compared to earlier builds:

The game now contains three full stages, each with increasing difficulty and grid size.

Stage 1: 3×3 (original map)
Stage 2: 5×5 (more enemies, more traps, more deliveries, randomized layout)
Stage 3: 10×10 (heavy enemy density, four required deliveries, and a full boss battle in the bottom-right corner)

Enemies are now randomized in Stages 2 and 3, making each run feel slightly different.

The soundtrack now loops endlessly instead of stopping when it reaches the end.

The intro sequence is now skippable for players who want to jump straight into the action.

The player now has a MaxHealth stat, allowing for more balanced mid- and late-game encounters.

Combat has been rebalanced so that defeating an enemy restores you to full health, making each encounter meaningful and preventing unfair trap-stacking deaths.

A new crafting system has been added:
Collect 5 Demon Shards
Use the new CRAFT command
Acquire the Demon Shard Sword, which increases your minimum attack damage to 10 per strike (not counting crits) and is designed to help players actually survive the final boss.

Stage progression is now fully implemented, meaning the player automatically descends into deeper Underworld delivery routes after meeting the delivery quota and defeating the necessary enemies.

Visual polish and user experience updates are planned as well, including clearer HUD formatting, improved map readability, enhanced feedback messages, and possibly a HELP command for new players in case they get stuck. If development time allows, the audio system may also be expanded with TIMED sound effects or unique musical themes per stage that occur during certain actions or commands (For example an attack sound effect could play when the user attacks an enemy).

Essentially, the overall goal is to take my current prototype and evolve it into a larger, more immersive, and more replayable game while keeping the humor, tone, and style that my game embodies.


About the soundtrack:

To clarify, I created all four songs that play in the current soundtrack myself and own all the rights to each. I have not uploaded them currently as they are incomplete,
however, I probably will sometime in the future. I'm including this here to explain the source for the soundtrack in case I'm asked about it because a situation happened in
another class where a teacher asked me to credit the creator of a soundtrack (because I did not clarify that was mine).


That's it, thank you for playing PIZZA FROM H E DOUBLE HOCKEY STICKS, hope you enjoy!
