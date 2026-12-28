# FS-41 Eclipse WSO

**Fly the Eclipse from the rear seat.** Let a teammate or the AI fly while you manage the radar, select targets, release stores and operate countermeasures.

[Download v0.1.3](https://github.com/jptecr2314/FS-41-Eclipse-WSO/releases/download/v0.1.3/FS-41-Eclipse-WSO.zip) · [Controls and installation](plugin/README.md) · [Source](plugin/) · [Credits](plugin/NOTICES.md)

![WSO view over the upper display with a designated track](images/forward.png)

## Try a sortie

1. Install **Aryx’s FS-41 Eclipse** and its dependencies first. The test setup used Nuclear Option 0.35.4, BepInEx 5.4.23.6, Blueprinter 2.2.2 and FS-41 Eclipse 1.2.5.
2. Merge the BepInEx folder from **FS-41-Eclipse-WSO.zip** into the game folder. Keep only one copy of Fs41Wso.dll. The aircraft is a separate download. No KR-67 or FS-20 package is required.
3. Choose the Eclipse and select **WSO**. In single player, use your own airframe and press **Fly with AI Pilot**. In multiplayer, run the same versions on the host and clients and choose the same faction.

## Choose your crew

**Use v0.1.3 on the server and both seats.** You can switch weapons and toggle radar in quick succession, even when both inputs reach the server together. Choose a seat to see teammates waiting for the other one.

| WSO chooses a pilot | Pilot reviews the request | Both seats confirmed |
| --- | --- | --- |
| ![Pilot list with Join and Quick Match](images/choose-panel.png) | ![WSO request with Accept and Decline](images/incoming-panel.png) | ![Pilot and WSO names marked ready](images/paired-panel.png) |

- **Pilot** — invite a WSO by name or review an incoming request. When both names show **READY**, choose the loadout and press **Fly**.
- **WSO** — select **Join** beside a pilot or accept an invitation. The pilot supplies the aircraft.
- **Accept / Decline** — a request holds both seats for up to 25 seconds. The sender can **Withdraw**. Use **Leave crew** to split up before launch or **Cancel** to leave the queue.
- **Quick Match** — automatic pairing only connects players who both opt in.
- **Fly with AI Pilot** — while waiting as WSO with no request pending, launch with your own Eclipse and loadout.

Already airborne? Use **F7** to open your rear seat to the team. The first eligible teammate can join that open seat directly.

## Rear cockpit

Look down to clear the HUD and read the displays. Hold **Alt** and click a tab, scroll over a screen to change pages, or right-click to go back. **F7** opens crew controls. If the displays are dark on a cold start, check aircraft power with the pilot.

![Flight and stores displays, countermeasures and tactical scope](images/down.png)

The cockpit images show the v0.1.0 flight test. The selector images show v0.1.2.

## Dedicated multiplayer in v0.1.3

Two crews boarded separate Eclipses in the same private session. Both WSOs selected their own pilot, switched stations and operated their own radar. After one connection dropped, the pilot kept control. The returning WSO joined the reopened seat while the other crew stayed together.

The test used four automated clients on one PC with 320 ms and 440 ms of simulated round-trip latency. Separate Steam accounts over the internet still need testing.

## Earlier flight tests

- **Single player** — selected the rear seat, switched to a stock aircraft and back, then boarded with an AI pilot.
- **Local UDP** — two players launched separate Eclipses with AI pilots. Both aircraft took off. Both WSOs had a HUD and working displays, toggled radar and selected a missile station. One WSO left without interrupting the other.
- **Human crew** — both players saw the same names. Requests worked in both directions, including decline, withdrawal, timeout and pairing again. The pilot retained flight control and the WSO kept their unused airframe. The rear screens powered up after engine start.

These checks used instrumented game sessions on one PC. Internet play between two Steam users still needs testing.

## Building the plugin

Run [build.ps1](plugin/build.ps1) in PowerShell. Use a Roslyn compiler compatible with the game’s managed assemblies.

```powershell
./plugin/build.ps1 -Game $gameDir -Core "$gameDir/BepInEx/core" -Compiler $cscPath -Output "$PWD/Fs41Wso.dll"
```

**WSO module by Jp.T · FS-41 Eclipse by Aryx.** This independent add-on contains no aircraft assets. See [notices and attribution](plugin/NOTICES.md).
