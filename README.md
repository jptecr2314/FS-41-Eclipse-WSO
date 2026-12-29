# FS-41 Eclipse WSO

**Fly the Eclipse from the rear seat.** Let a teammate or the AI fly while you manage the radar, select targets, release stores and operate countermeasures.

[Download v0.1.9.1](https://github.com/jptecr2314/TOP-SECRET-PROJECT-DO-NOT-ENTER/releases/download/v0.1.9.1/FS-41-Eclipse-WSO.zip) · [Controls and installation](plugin/README.md) · [Source](plugin/) · [Credits](plugin/NOTICES.md)

![WSO view over the upper display with a designated track](images/forward.png)

## Try a sortie

1. Install **Aryx’s FS-41 Eclipse** and its dependencies first. The test setup used Nuclear Option 0.35.4, BepInEx 5.4.23.6, Blueprinter 2.2.2 and FS-41 Eclipse 1.2.5.
2. Merge the BepInEx folder from **FS-41-Eclipse-WSO.zip** into the game folder. Keep only one copy of Fs41Wso.dll. The aircraft is a separate download. No KR-67 or FS-20 package is required.
3. Choose the Eclipse and select **WSO**. In single player, use your own airframe and press **Fly with AI Pilot**. In multiplayer, run the same versions on the host and clients and choose the same faction.

## Shared kill credit in v0.1.9.1

The pilot and WSO now appear together in the kill feed when the Eclipse gets the kill. Two players split the aircraft’s points and personal payout equally. A pilot flying alone or a WSO with an AI pilot receives the full share. The game checks the crew at the time of destruction and awards the faction once.

## WSO navigation

Open the full map and select **NAV**. With an AI pilot, you can plan the flight from the rear seat. With a human pilot, your route appears on the map and your steering cues appear on the pilot’s HUD. The pilot keeps flight control.

**Right-click** to set a destination. **Shift + right-click** adds another point, up to 12 in total. Set a cruise profile under **ALL LEGS** and use the arrows to give individual waypoints their own altitude and speed. Press the value to remove an override.

![Setting 2,000 m and 700 km/h for the second waypoint](images/nav.png)

**HDG** temporarily suspends the route. Press the heading value to resume. **ORBIT** replaces the route with a circle at the first waypoint or your current position. Choose the radius and direction on the map. [See all navigation controls](plugin/README.md#wso-navigation).

NAV uses a free side key. The TNK slot shown here was reserved for testing. No tanker add-on is required.

## Choose your crew

**Use v0.1.9.1 on the server and both seats.** You can switch weapons and toggle radar in quick succession, even when both inputs reach the server together. Choose a seat to see teammates waiting for the other one.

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

Move the mouse to look around. The minimap follows your aircraft. Left-click a tracked enemy near the center of the view to designate it. Click empty sky to clear the designation.

| Task | Controls |
| --- | --- |
| Select a missile or bomb | Use the weapon wheel, Next/Previous Weapon or Alt-click a station on **STRS**. |
| Release the selected store | Use the mapped Fire button or Alt-click **RELEASE** when ready. The pilot keeps the guns. |
| Use countermeasures | Cycle modes with Next Countermeasure and hold Countermeasures to activate. Alt-click **FLARES** or **JAMMER** on the left panel for direct access. |

The weapon count updates after release without switching stations. The rear cockpit plays the native missile alarm. Warning lights respond to incoming missiles and terrain.

Look down to read the displays. The flight instruments fade while the native notch bar stays visible during a radar missile warning. Hold **Alt** and click a tab, scroll over a screen to change pages, or right-click to go back. **F7** opens crew controls. If the displays are dark on a cold start, check aircraft power with the pilot.

![Flight and stores displays, countermeasures and tactical scope](images/down.png)

The cockpit images show the v0.1.0 flight test. The selector images show v0.1.2.

## Map and radar in v0.1.8

Open the full map as WSO and **left-click a tracked enemy**. Your pilot gets the same designation. Select a different contact to switch, or close the map to follow the target on TAC. Click empty sky from the cockpit to clear it.

The rear seat now receives radar updates when the state changes and when you rejoin. **STBY** means the radar is switched off. **FAIL** means it is inoperative. The scan sector disappears in both cases. Team tracks can still appear on the scope.

On the left display, **[FLARES]** and **[JAMMER]** tell you which countermeasure the button will operate. The separate jammer status shows whether it is transmitting.

## Tactical display in v0.1.7

Open **TAC** on either rear display. Hold **Alt** and click **+** to see farther or **−** to focus on nearby contacts. Both displays and the side repeater use the same scale, from **10 to 160 km** or **5 to 80 NM**. Changing the scale keeps your target selected and leaves the radar alone.

![Rear tactical display at 40 km with a designated Ifrit and three contacts](images/tac-40.png)

The top of the scope points along your nose. **09** is off your right wing and **18** is behind you. The shaded sector pulses with the radar scan. Datalink tracks can appear beyond it.

The amber circle marks your designated target. The right column keeps its range, bearing, altitude, heading and closure visible even when you zoom in past it. A positive **CLS** means the distance is shrinking. **TRKS** counts only contacts within the displayed radius.

## Ground contacts in v0.1.6

Switch to the AAM-45 and ordinary ground contacts return to dots after the initial highlight. Designate a vehicle to pick it out of the group. The WSO visor now follows the pilot’s HUD filtering rules when the selected weapon or its safety state changes.

In a controlled 3D HUD test, three tanks and one APC matched the Eclipse without this module. A separate offline flight with an AI pilot confirmed the filter change after takeoff. On a private dedicated server, an automated crew tested ammunition updates and reconnection with 240 ms of simulated round-trip delay. The selected station can change on reconnect.

## Flight checks in v0.1.5

With an AI pilot, the WSO fired an AAM-45 using the MFD and, in a separate flight, the mapped Fire action. The 3D indicator, WSO readout and stores page all went from six missiles to five. A simulated radar missile threat kept the notch bar active while the WSO looked down.

Two crews on a private dedicated server received updated ammo counts with 240 ms of simulated round-trip delay. One WSO disconnected and rejoined the same aircraft. Both crews retained radar control with intact radars. These tests used automated clients on one PC. Live launches were tested offline.

## Flight checks in v0.1.4

In an offline flight with an AI pilot, the WSO switched stations, launched an AAM-45, used flares and toggled the jammer. A simulated missile threat activated the native alarm and flashing lights.

On a local dedicated server, two automated clients verified the MFD station selection, radar controls and reconnection with 180 ms of simulated round-trip delay. Weapon release and countermeasures were tested offline. Physical mouse input and internet play with separate Steam accounts still need testing.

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
