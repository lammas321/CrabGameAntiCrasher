# 1.2.0
- More packets that the game itself never sends are discarded, and those who send them are flagged.
  - Punches, deaths and item uses with an invalid direction.
  - Damage from items that don't exist, or snowball hits with something that isn't a thrown snowball.
  - Button presses outside of Bustling Buttons.
  - Animations other than crouching.
  - Chat messages longer than the game could ever send.
  - 4 more types of unused packets from players, and 6 from hosts.
- As the host, players are flagged for doing things while frozen at the start of a round.
  - This covers punching, pressing buttons, and using, dropping, picking up and hitting others with items.
  - Only the game's own items and objects count, so modded ones still work.
- As the host, players can't spam everyone else in the lobby with packets anymore.
  - Movement, crouching, held items, item uses, snowball piles, the ready button, spawn requests, cosmetics and item drops are only passed on about as often as the game normally sends them.
  - Cosmetics and item drops that are far too large are discarded.
  - Nobody is flagged for this, since lag can cause some of it.
- Chat messages can't fake messages from other players anymore.
  - Line breaks and other control characters are replaced with spaces.
  - As the host, messages over the game's length limit are cut short.
- As the host, players can't give themselves weapons by pretending to hold one and picking it up.
- As the host, players can't use an item sooner after getting it than the game allows. They aren't flagged for it.
- As the host, held items of players who haven't spawned and repeated deaths aren't passed on anymore, as they can break the game for others.
- Players looking further up or down than possible are now shown looking straight up or down.
- Damage and deaths with an invalid direction from the host are corrected where possible, so you won't miss someone dying.
- Players' chat drops only have to be half a second apart now, instead of a whole second.
- Fixed players getting banned for hitting Tantan with a snowball that was already gone for the host.
- Fixed players getting flagged for using mods with a reload animation.
  - PlayerReload packets are still discarded, just without flagging anyone.
- Fixed PacketLogging not logging anything the first time it was used.

# 1.1.1
- Now forces players hiding with ShadowMod (or having just recently joined) to be listed in the player list.

# 1.1.0
- Added UnauthorizedServerPacketFromNonHost detection.
- Added logic to be able to handle more than the 70 packet per frame limit the game normally has.
- Slight change to ensure exceptions from packets being handled are properly suppressed.
- Slight improvements to the packet logger, such as including the timestamp and how many packets were handled that frame.
- Clients using the mod will now trim excess characters from Chatbox.messages after Chatbox.ForceMessage, like Chatbox.AppendMessage does.
- The host will ignore player chat drops if the drop comes from a player with potential rich text (bold, color, size, etc) in their name.
- The host will ignore player chat drops if the drop comes from a player that just had a drop less than a second ago.

# 1.0.0
- Initial release.