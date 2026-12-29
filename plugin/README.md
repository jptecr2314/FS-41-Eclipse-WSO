# FS-41 Eclipse WSO

Fly the Eclipse from either seat. Choose **Pilot** or **WSO** in the **Seat** row above the loadout value. The selected seat turns green. In single player, buy an airframe as usual, choose WSO and press **Fly with AI pilot**. An AI pilot handles the sortie.

## Install

Use Nuclear Option 0.35.4, BepInEx 5.4.23.6, Blueprinter 2.2.2 and Aryx's FS-41 Eclipse 1.2.5. Install the Eclipse first. Merge this package's BepInEx folder into your game directory. Remove any older copy of Fs41Wso.dll. No other aircraft family is required.

## Multiplayer

Run **0.1.9.1** on the server and all players using crew features. The rear weapon indicator updates after a launch without switching weapons. Looking at the MFDs hides the flight instruments while keeping the native notch cue available.

### Shared kill credit

When two players fly together, they split the Eclipse's score and personal payout **50/50**, regardless of who fired. This also applies to partial damage credit. A solo pilot or a WSO flying with AI gets the full personal share. The faction receives its usual points and funds once.

The crew at the time of destruction gets the credit. If the Eclipse is the credited attacker, the kill feed shows both names in a single line.

## WSO navigation

Open the full map. **Right-click** to set a destination and **Shift + right-click** to append up to 12 points in total. **Left-click** still designates a tracked enemy. The numbered route stays active after closing the map. The **NAV** side key uses a free map slot and opens automatically when you place a point.

Use **<** and **>** to select ALL LEGS or a particular waypoint. ALT and SPD set the targets for the leg **toward** that waypoint. All legs inherit the common settings until overridden. Press the waypoint name to return to ALL LEGS. Press an ALT or SPD value to clear its override. HOLD ALT temporarily takes priority over altitude targets. Changing the active altitude also releases the hold.

* ALT adjusts in 500 m steps (500–16,000 m above sea level). SPD adjusts in 50 km/h steps (450–1,600 km/h).
* HDG adjusts in 5 degree steps. A manual heading suspends the route. Press the heading value to resume.
* CLIMB and DESC adjust the target altitude ramp in 5 m/s steps. RAD adjusts the orbit radius in 0.5 km steps. LEFT and RIGHT set the orbit direction. These settings apply to the whole flight. Press a numeric value to reset it.
* Speed, altitude and vertical rate are guidance targets. Short legs, aircraft performance, terrain avoidance and turns can prevent reaching them. With a human pilot, the HUD shows the requested heading or bearing, altitude and speed.

| NAV key | With an AI pilot |
| --- | --- |
| ORBIT | Circle the first waypoint, or the aircraft's current position if the route is empty. Replaces the route. |
| HOLD ALT | Toggle the current altitude above sea level. Available above 30 m of terrain clearance. Terrain avoidance takes priority. With no route, hold course. |
| RTB | Return to a compatible friendly airbase. The native pilot takes over for approach and landing. |
| AUTO | Clear the route, orbit and flight settings. Resume autonomous flight. |

You can plot a route on the ground. AI follows it after the takeoff phase. Threat avoidance and low fuel can override navigation. Once the native approach begins, the route controls are unavailable. With a human pilot, orders are advisory only. The pilot sees the route on the map and a bearing and distance cue on the HUD. The pilot keeps flight control. A new rear seat session starts with a clear route.

Open the full map and left-click a tracked enemy icon to designate it for the aircraft. Click another contact to switch targets. Close the map to return to the rear seat with the designation intact. In the cockpit, left-click empty sky to clear the target.

On the left display, brackets mark the countermeasure selected with **Next Countermeasure**. The flare count and jammer status stay visible. **[JAMMER]** means the control is selected. **ON** means the jammer is transmitting.

The WSO visor uses the game's HUD filters for the active weapon and its safety state. Switching to an air-to-air missile lets ordinary ground contacts shrink to dots according to your HUD settings. Newly spotted or designated targets can still show full icons.

On either **TAC** page, hold **Alt** and click **+** to increase the displayed range or **−** to decrease it. The two main displays and the side repeater share the same scale. Choose 10, 20, 40, 80 or 160 km (5, 10, 20, 40 or 80 NM). The scope starts at 40 km or 20 NM. Changing the scale leaves radar detection and target selection unchanged.

The WSO HUD, displays and F7 panel share the aircraft's radar status. **ON** means active, **STBY** means switched off, **FAIL** means inoperative and **N/A** means unavailable. The rear seat receives the current state when you join or reconnect. Only an active radar shows a scan sector.

The scope is heading-up. Read relative bearings clockwise in tens of degrees (09 is right, 18 is aft). The small compass and HDG show your heading. The shaded sector follows the radar, with a pulse on each scan. Team contacts may appear outside that sector. Diamonds mark aircraft, dots mark ground units, triangles mark ships and chevrons mark missiles. Selected contacts are circled in amber.

TRKS counts contacts inside the displayed radius. The right column follows the designated target even beyond the display range. BRG and HDG show absolute bearing and target heading. Positive CLS means closing. LAST indicates a last-known position. LSR, RDR, FLA and NAV indicate active laser designation, operating radar, flares remaining and navigation lights.

1. Choose **Pilot** or **WSO** on the Eclipse. The list shows players on your team waiting for the other seat.
2. As WSO, press **Join** beside a pilot. As pilot, press **Invite** beside a WSO. The other player can **Accept** or **Decline**. A request reserves both players for up to 25 seconds. Use **Withdraw** to return to the list.
3. For automatic pairing, both players can opt into **Quick Match**. **Stop search** returns to manual selection.
4. Check both names and **READY** before launch. The pilot chooses the loadout and presses **Fly**. **Leave crew** dissolves the pair before launch. **Cancel** exits the waiting list.

While waiting without a pending request, a WSO can choose **Fly with AI Pilot** using their own airframe and loadout. Buy or requisition an Eclipse first if needed. The host confirms the AI only if you are still available.

Already flying? Use **F7** to open your rear seat to your team. This is an open seat, so the first eligible teammate can join directly. The F7 list shows pilot names.

## Rear seat

- The upper display starts on Flight and the lower on Stores. The left strip shows flares and jammer status. The right scope shows contacts tracked by your team within range.
- The WSO HUD shows sensor status, flare count, jammer, view bearing, speed, radar altitude and the selected store. A designated track adds bearing, range, closure and a direction cue. The HUD clears when you look at any of the four displays or hold Alt to interact. Look outside to bring it back.
- Hold Alt and click a tab on either central display. Scroll over a display to change its page. Right-click to go back. The mapped pitch, roll and yaw controls also navigate the displays.
- Look around with the mouse. The minimap follows your aircraft. Left-click or use Select to designate a tracked enemy near the center of your view. Aim at empty sky and click to clear. Hold Alt to use the panels instead.
- Use Next Weapon, Previous Weapon or the weapon wheel to select a missile or bomb. Use the mapped Fire control to release. Left-click is reserved for designation. On the Stores page, Alt-click a station, then Alt-click **RELEASE** when ready. Guns stay with the pilot.
- Hold Countermeasures to use the mode indicated on your HUD. Next Countermeasure cycles available modes. Alt-click **FLARES** on the left panel for a burst or **JAMMER** to toggle jamming.
- F7 also provides stations, target designation, release, radar and countermeasures. The key is configurable in jpt.fs41wso.cfg. Actions depend on the aircraft's equipment, target and flight state. Countermeasures are inhibited on the ground.
- The normal eject command from the rear seat leaves the pilot aboard. Pilot ejection uses the Eclipse's native sequence.

Jp.T
