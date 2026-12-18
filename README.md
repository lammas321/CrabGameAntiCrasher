Depends on [CrabDevKit](https://thunderstore.io/c/crab-game/p/lammas123/CrabDevKit/). Mod managers install it for you, but if you install mods by hand, get its latest version too.

## What does this do?
- P2P sessions and packets from those who aren't in your current lobby are discarded, avoiding any 24/7 crashers targeting you.
- Packets which would result in invalid game state (NaN, Infinite, or impossible values) are discarded, and those who send them are flagged.
- Packets that are normally unused by the game are discarded (WelcomeReceived, PingPong, ColorChangeRequest, RequestGameStartedCooldown, VoiceData, PhysicsObjectSnapshot, SyncObject, TryBuyItem), and those who send them are flagged.
  - PlayerReload is discarded too, but nobody is flagged for it, as some mods send it for a harmless reload animation.
- Chat messages can't contain line breaks, which could be used to fake messages from other players.
- Any exceptions that occur during the handling of any packet are ignored, as to avoid packets being handled later that frame being lost.

### As the host
These protect everyone in your lobby, even those without Anti Crasher.
- Players are flagged for punching, pressing buttons, or using, dropping, picking up and hitting others with items while frozen at the start of a round. Only the game's own items and objects count, so modded ones still work.
- Players can't spam everyone else with packets. Anything sent more often than the game normally would is held back or discarded, without flagging anyone, since lag can cause some of it.
- Cosmetics and item drops that are far too large are discarded.
- Players can't give themselves weapons by pretending to hold one and picking it up, or use an item sooner after getting it than the game allows.

Anti Crasher is for stopping crashers, and catches a few cheats along the way. It isn't a full anti-cheat.

## What does it mean when someone is flagged?
- A log and chat message (optionally disabled via config) is sent to notify you of what was flagged and who triggered it.
- If you're a client, under certain conditions you'll stop future P2P with the crasher. If the crasher is the host, you'll immediately leave the lobby.
  - Certain conditions include if the crasher is directly sending the packets to you.
  - If the crasher sends a crasher packet to the host and that's forwarded to you (because the host doesn't have Anti Crasher), you'll flag and discard it, but won't stop P2P with the host.
- If you're the host, you'll ban them and discard future packets from them until they rejoin.
  - If you have [PersistentData](https://thunderstore.io/c/crab-game/p/lammas123/PersistentData/), you may optionally enable permanently banning those who are flagged via config.

## Anti Shadow Mod
- As a host, not all players are always listed in your player list (for some reason), some may be hidden for a short period after joining, or hidden via a mod they use (Shadow Mod).
- Now, players that would have normally been hidden from your the player list will be listed with a yellow background, allowing you to know they exist and moderate them as normal.

## Config
These are in `BepInEx/config/lammas123.AntiCrasher.cfg`.
- ChatFlags: If you should be told in chat when someone is flagged. Flags are always in the log.
- PersistentDataBans: If those flagged in your lobbies should be permanently banned, which needs PersistentData.
- PacketLogging: If every packet you receive should be logged to `BepInEx/PacketLog.txt`, which is off by default. The file is cleared each time you start the game.
  - Each packet is logged with the time, the Steam name and ID of who sent it, and everything in it. That includes chat messages, movement, item uses and cosmetics, but not voice chat.
  - The contents are written as hex, so you can't read them at a glance, but anyone with the file can turn chat messages back into text.
  - Those who try to connect to you from outside your lobby are logged too, with just their Steam name and ID.

## Found a problem?
Let me know by opening an issue on [GitHub](https://github.com/lammas321/CrabGameAntiCrasher/issues), or by reaching out to me (`@lammas123`) in the [CrabGame+ Discord](https://discord.gg/jBGMZqndT3), with:
- What happened, and what you were doing at the time.
- `BepInEx/LogOutput.log` from that session. It's overwritten the next time you start the game, so grab it first.
- Which other mods you have installed.
- If the game crashed, the newest folder in `%TEMP%\Dani\Crab Game\Crashes`.

If someone was flagged who shouldn't have been, or wasn't when they should have, include the reason Anti Crasher gave and what they were doing. With PacketLogging on, `PacketLog.txt` helps a lot, but it also has the chat messages you received (see [Config](#config) for what else is in it).

These files can contain your Windows username and players' Steam names, so send them to me privately on Discord if you'd rather not post them.

Parts of Anti Crasher's code were written with the help of AI (Claude). I decide what it does and how it should work, review the code myself, and test it thoroughly in game before releasing it.