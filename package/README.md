# SortByWeightButton

A small companion for **[Quick Stack Store Sort Trash Restock](https://thunderstore.io/c/valheim/p/Goldenrevolver/Quick_Stack_Store_Sort_Trash_Restock/)**. It adds a **W** button under the S button that sorts your inventory by weight, and gives the little S, R and Q buttons hover text so you can tell what they do.

## What it does
- **W button:** sits right under the S button, with the same look and hover highlight. Click it to sort your inventory by weight, heaviest stack first. Items fill from the bottom-left slot, left to right, then up a row, the same way the game fills your inventory.
- **Leaves your setup alone:** it uses Quick Stack Store's own sort, so favorited items and slots, the hotbar (if you have it set to stay put) and the equipment and quick slots are not moved. The S button keeps sorting by whatever you set in Quick Stack Store.
- **Hover text:** "Sort by weight" on W, and text on the other small buttons:
  - S: "Sort inventory (by type)". The part in brackets follows Quick Stack Store's `SortCriteria` setting.
  - R: "Restock from nearby containers"
  - Q: "Quick stack into nearby containers"
  - Star: "Favorite mode: click items to favorite them"

## Config (`scooby_drew902.valheim.sortbyweightbutton.cfg`)
- `[General] Enabled` (true): show the W button.
- `[General] Add hover text` (true): one switch for the hover text on all five buttons. Turn it off for no hover text.
- `[General] Heaviest first` (true): false = lightest first.
- `[General] Whole stack weight` (true): sort by the weight of the whole stack. False = the weight of a single item.
- `[Button] Label` (W), `Hover text` (Sort by weight), `Vertical offset` (-40, how far below S the button sits).
- `[Other buttons]` `S hover text`, `R hover text`, `Q hover text`, `Favorite toggle hover text`. In the S text, `{criteria}` is replaced by the current sort type.

## Requirements and notes
- **Client side only.** The server needs nothing from this mod. Install it for each player who wants it.
- Requires **[Quick Stack Store Sort Trash Restock](https://thunderstore.io/c/valheim/p/Goldenrevolver/Quick_Stack_Store_Sort_Trash_Restock/)** by Goldenrevolver (a Thunderstore mod; it is not on Hexium). Tested with 1.4.16 and Valheim 1.0.30.
- The mod reaches into Quick Stack Store by reflection. If a future version changes the parts it uses, the mod writes a warning to the BepInEx log and does nothing, instead of breaking the game.
- Look for `Sort By Weight Button 1.0.0 loaded.` in `BepInEx/LogOutput.log` to see that it is running.

## Credits
[Quick Stack Store Sort Trash Restock](https://thunderstore.io/c/valheim/p/Goldenrevolver/Quick_Stack_Store_Sort_Trash_Restock/) is by Goldenrevolver. This mod contains none of its code.

## License
GPL-3.0. Source code is linked from this mod's website.
