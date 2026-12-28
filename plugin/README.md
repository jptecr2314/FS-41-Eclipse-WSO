# FS-41 Eclipse WSO

Fly the Eclipse from either seat. Choose **Pilot** or **WSO** in the **Seat** row above the loadout value. The selected seat turns green. In single player, buy an airframe as usual, choose WSO and press **Fly with AI pilot**. An AI pilot handles the sortie.

## Install

Use Nuclear Option 0.35.4, BepInEx 5.4.23.6, Blueprinter 2.2.2 and Aryx's FS-41 Eclipse 1.2.5. Install the Eclipse first. Merge this package's BepInEx folder into your game directory. Remove any older copy of Fs41Wso.dll. No other aircraft family is required.

## Multiplayer

Use the same versions on the host and clients. Select **WSO** to wait for a teammate flying an Eclipse in your faction. If a pilot joins, they choose the loadout and launch. You can also join an open rear seat via F7.

While waiting, you can choose **Fly with AI pilot** instead. Use your own airframe and loadout, just like in single player. Buy or requisition an Eclipse first if needed. The host confirms the AI pilot only if you are still unmatched. The AI flies while you operate the rear seat. **Cancel** leaves the queue without launching.

## Rear seat

- The upper display starts on Flight and the lower on Stores. The left strip shows flares and jammer status. The right scope shows contacts tracked by your team within range.
- The WSO HUD shows sensor status, flare count, jammer, view bearing, speed, radar altitude and the selected store. A designated track adds bearing, range, closure and a direction cue. The HUD clears when you look at any of the four displays or hold Alt to interact. Look outside to bring it back.
- Hold Alt and click a tab on either central display. Scroll over a display to change its page. Right-click to go back. The mapped pitch, roll and yaw controls also navigate the displays.
- Use F7 for stations, target designation, release, radar and countermeasures. The key is configurable in jpt.fs41wso.cfg. Actions depend on the aircraft's equipment, target and flight state. Countermeasures are inhibited on the ground.
- The normal eject command from the rear seat leaves the pilot aboard. Pilot ejection uses the Eclipse's native sequence.

Jp.T
