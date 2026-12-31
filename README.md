# Remove Starting Roads (Cities: Skylines II mod)

Removes every road and highway a map comes with when you start a **new** city, so you start on bare land.
Train tracks and anything owned by a building are kept. Outside connections go with the roads (use your
outside-connection mod to add your own).

Safety:
- Only runs when a new city is started (not when loading a save), or when you press "Remove all roads now" in Options.
- Refuses to do anything in a city that has any households, so it can't wipe a city you've built.

Options (Options → Remove Starting Roads):
- Remove the map's roads when starting a new city (on by default)
- Remove all roads now (button, asks for confirmation)

Installed at:
  ~/.local/share/Steam/steamapps/compatdata/949230/pfx/drive_c/users/steamuser/AppData/LocalLow/Colossal Order/Cities Skylines II/Mods/RemoveStartingRoads/RemoveStartingRoads.dll

Uninstall: delete that RemoveStartingRoads folder.

Build: `~/.dotnet/dotnet build -c Release` here (references the game's DLLs read-only), then copy
bin/Release/RemoveStartingRoads.dll into the folder above.

Publish: `tools/publish.sh Check` validates offline, `tools/publish.sh` does the first upload to Paradox Mods,
`tools/publish.sh NewVersion` / `Update` later on. The page text is in Properties/PublishConfiguration.xml.
The image is Properties/Thumbnail.svg, rendered to Thumbnail.png (512 x 512) with rsvg-convert.

Log: .../Cities Skylines II/Logs/RemoveStartingRoads.log
