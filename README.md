# FS-41 Eclipse WSO

**Fly the Eclipse from the rear seat.** Let a teammate or the AI fly while you manage the radar, select targets, release stores and operate countermeasures.

[Download v0.1.1](https://github.com/jptecr2314/FS-41-Eclipse-WSO/releases/download/v0.1.1/FS-41-Eclipse-WSO.zip) · [Controls and installation](plugin/README.md) · [Source](plugin/) · [Credits](plugin/NOTICES.md)

![WSO view over the upper display with a designated track](images/forward.png)

## Try a sortie

1. Install **Aryx’s FS-41 Eclipse** and its dependencies first. The test setup used Nuclear Option 0.35.4, BepInEx 5.4.23.6, Blueprinter 2.2.2 and FS-41 Eclipse 1.2.5.
2. Merge the BepInEx folder from **FS-41-Eclipse-WSO.zip** into the game folder. Keep only one copy of Fs41Wso.dll. The aircraft is a separate download. No KR-67 or FS-20 package is required.
3. Choose the Eclipse and select **WSO**. In single player, use your own airframe and press **Fly with AI Pilot**. In multiplayer, run the same versions on the host and clients and choose the same faction.

| Multiplayer seat selector | What happens |
| --- | --- |
| **Pilot** | Wait for a WSO, then launch with your loadout. |
| **WSO** | Wait for a pilot. If a teammate joins before the host confirms an AI pilot, the teammate launches the aircraft. |
| **Fly with AI Pilot** | While unmatched, buy or requisition an airframe if needed and fly with your own loadout. The server runs the AI pilot. |
| **Cancel** | Leave the queue without deploying. |

![Multiplayer selector while waiting for a pilot, v0.1.1](images/ai-option-panel.png)

## Rear cockpit

Look down to clear the HUD and read the displays. Hold **Alt** and click a tab, scroll over a screen to change pages, or right-click to go back. **F7** opens crew controls. If the displays are dark on a cold start, check aircraft power with the pilot.

![Flight and stores displays, countermeasures and tactical scope](images/down.png)

The cockpit images show the v0.1.0 flight test. The selector image shows v0.1.1.

## Test coverage

- **Single player** — selected the rear seat, switched to a stock aircraft and back, then boarded with an AI pilot.
- **Local UDP** — two players launched separate Eclipses with AI pilots. Both aircraft took off. Both WSOs had a HUD and working displays, toggled radar and selected a missile station. One WSO left without interrupting the other.
- **Human crew** — a pilot joined a waiting WSO. The pilot retained flight control and the WSO kept their unused airframe. The rear screens powered up after engine start.

These checks used instrumented game sessions on one PC. Internet play between two Steam users still needs testing.

## Building the plugin

Run [build.ps1](plugin/build.ps1) in PowerShell. Use a Roslyn compiler compatible with the game’s managed assemblies.

```powershell
./plugin/build.ps1 -Game $gameDir -Core "$gameDir/BepInEx/core" -Compiler $cscPath -Output "$PWD/Fs41Wso.dll"
```

**WSO module by Jp.T · FS-41 Eclipse by Aryx.** This independent add-on contains no aircraft assets. See [notices and attribution](plugin/NOTICES.md).
