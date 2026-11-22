# Publishing on the Steam Workshop

Mods are uploaded **from the game**, with your Steam account. You don't need any Steamworks tool.

## First upload

1. Fill `mod.json`: `name` and `description` become the Workshop item's title and description.
2. Add a `preview.png` (or `.jpg` / `.gif`) next to `mod.json`: the Workshop thumbnail. Square, under 1 MB.
3. `dotnet build -t:ModInstall`, then start Slotrunner through Steam.
4. Mods > your mod > **Publish**, and pick the visibility:
   - **Public**: everyone can find it.
   - **Friends only**: your Steam friends.
   - **Hidden**: only you. Good for a first test: subscribe from another account, or change it later.
5. Steam uploads the installed mod folder. The **Page** button opens the item.

If you never accepted the Steam Workshop legal agreement, the item stays hidden until you accept it on the item's page
(the game tells you). Then write a proper description and add screenshots there.

## Updating

Change `version` in `mod.json` (and optionally `change_note`, shown in the item's change log), rebuild, install, then
Mods > your mod > **Update**.

- Updates only send the files, the preview and the tags. Title, description and visibility are edited on the Workshop page.
- The game remembers which item belongs to which mod id in `user://workshop.cfg`, on this computer.
  To update from another computer, put the item's id in `mod.json`: `"workshop_id": 3141592653`
  (it's the number at the end of the item's URL).
- **Never change your mod id** after publishing: it's how the game recognises your mod, and the Mods
  screen's on/off setting is stored by id.

## Tags

The game tags the item with what it adds: `Games`, `Boons`, `Events`, `Challenges`, `Challenge runs`.
Add your own in `mod.json` with `"tags"`.

## FYI, Load priority

A copy in the local mods folder with the same id wins over the Workshop one: delete your local copy if you want to
check what players get.

## Checklist

- [ ] Ids are prefixed with your mod id.
- [ ] Everything is under `res://mods/<mod_id>/` (icons at the convention paths).
- [ ] The mod loads from a clean state: delete `dist/` and the installed copy, then run `ModInstall` again.
- [ ] No errors in the Mods screen or in `godot.log`.
- [ ] `version` bumped.
