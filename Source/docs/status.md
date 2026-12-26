# Status

What has been checked, and how.

## Magic Keyboard (2021), Lightning: added in this fork, not yet tried on a keyboard

- PIDs 029C, 029A and 029F are listed in the driver package. The keyboard collection in the 029C Bluetooth descriptor is
  byte for byte the A3203's, so the prebuilt 1.7.0.0 DLL is used unchanged (`tests/BtHidTests.c`). For 029A and 029F, and
  for the cable (MI_01), this is assumed from the other models.
- The lock key locks the PC (the default) while Orchard runs. The driver still sends Delete; Orchard swallows it and calls
  LockWorkStation on release. Only for keyboards on the driver without a numeric keypad, which have no Delete key.
- Battery: a card by the tray shows the level for 5 seconds when a device connects (Settings > Devices > "Show the battery
  when a device connects"), and pointing at the tray icon reads it again. On a PC with Magic Utilities 3.1.5.3 installed
  the 2021 keyboard had no battery collection (its driver shows only keyboard, consumer and system controls), so the level
  could not be read; Orchard then says "battery hidden by Magic Utilities". The card was checked in Wine, not on Windows.
  On a real 2021 keyboard over Bluetooth (Windows 11 26H2, 26 December 2026) Orchard showed that text while Magic
  Utilities was installed, and a battery level after it was removed. The card itself was not confirmed yet.
- The first driver install on that PC (test 2) failed with exit code 1 and undid itself. Its region writes times as 02.09.54, so
  the safety task's start time was not valid XML; fixed in test 3 (invariant time format, with a test). Not retried there yet.
- On that PC the keyboard hook went silent for a few seconds around the use of administrator windows (Command + Tab then arrives as
  Windows + Tab). orchard.log now says when the window in front runs as administrator; "Also work in admin windows" is the way out.
- F1 and F2 change the brightness on that PC (test 3). The first of three F1 presses still reached Windows as F1: Windows runs the
  hook before Raw Input says which keyboard it was, so the first key after typing on the laptop's own keyboard counted as the
  laptop's (Command + Tab then opened Task View). Test 4 puts it right as soon as Raw Input names the Apple keyboard
  (`KeyHookProcessor.OnRaw`, `KeyboardSwitchTests`). The app in front still sees that one F key. Not confirmed on the PC yet.
- The other way round is not covered: the first shortcut on the laptop's keyboard right after the Apple one is still remapped.
- Updates from the original project are off (`UpdatePolicy.HasOwnFeed`), because they would replace this build.

## On a real device

- Magic Keyboard with USB-C (2024) over Bluetooth, Windows 11: detected, named and shown with its battery level.
- The same keyboard over USB, with its MI_00 interface bound to WinUSB: battery level and charging read from report 0x90.

## By unit tests (fake input)

- Apple device detection from USB and Bluetooth device paths, including the Magic Keyboard with USB-C over
  Bluetooth with the globe key driver (its keyboard is the driver's child collection, `...&Col01&Col01`).
- The settings window: every drop-down on the Keyboard and Trackpad tabs opens and closes the way a click does,
  in the tests and in the release build (`--self-check`).
- Remapping only keys that come from the Apple keyboard, with no feedback loops and no stray Start menu.
- Fast Command + Tab on a busy PC: a model of Windows' key queue (keys typed while the hook is busy queue ahead of
  Orchard's own, Raw Input before or after the hook, Windows sometimes not waiting for the hook) drives the hook's
  real code; every Tab arrives once with Alt and never with the Windows key when the hook decides.
- A lone tap of the key that acts as the Windows key (Option with Command = Alt) reaches Windows as Windows down
  and up with nothing in between or right behind, over the cable and Bluetooth, with Raw Input before or after
  the hook, through 250 ms timer ticks, and even when GetAsyncKeyState reports the swallowed key as held;
  Option + E, D and Tab still reach Windows as Windows + E, D and Tab.
- Command and Control swap and the other layouts, Command+Tab, Command+Q, Command+Space, Command+Shift+3/4/5,
  Command and Option with arrows and Backspace.
- Top row as media keys or F1 to F12, Mission Control, Launchpad, Spotlight, Dictation, Do Not Disturb.
- Fn layer: Fn+Backspace, Fn+arrows, the stand-in Fn keys, F24 as Fn, the A1314 Fn report, Eject.
- Lock key (Consumer 0x019E) as forward Delete from a readable HID report; Backspace and Eject unchanged. On the
  Magic Keyboard with USB-C the globe key driver 1.6.0.0 does it in the keyboard report (Delete down and up over
  the cable and Bluetooth, Backspace, globe and Fn unchanged; driver tests in
  [keyboard-driver.md](keyboard-driver.md)), and a Delete from the driver passes through Orchard untouched. The
  `LockMapping` value is read exactly as the driver reads it. Driver 1.6.0.0 was installed and confirmed over
  Bluetooth on 7 December 2026 (globe confirmation). The lock key was tested by hand on the Magic Keyboard with
  USB-C over the cable on 11 December 2026; that test is closed.
- Modifier layout in the globe key driver (1.7.0.0, Orchard 0.3.8): the driver swaps Command with Option or
  Control in the keyboard report (every globe mode, lock setting and all 256 modifier states, over the cable and
  Bluetooth, through a model of Windows' keyboard driver). Orchard never swaps a key the driver already swapped,
  for every combination of driver layout and setting; a lone Option tap and Command + Tab pass through as the
  real keys; Command shortcuts and Right Option as Fn still go by the physical key. The `ModifierLayout` value
  is read exactly as the driver reads it. Not yet installed on the keyboard.
- Device refresh: after a device change or Orchard's own driver install, Orchard reads its devices again once
  the changes settle; details read while a keyboard is still starting are read again (at most once a second).
- One install for the cable and Bluetooth (Orchard 0.3.8): the install script's two-connection flow, the
  partial undo that keeps the first connection's driver, and InfVerif on the full INF and both one-connection
  INFs are checked by the setup-script tests; the flow has not been run on the keyboard yet.
- Battery: report 0x90 and descriptor parsing, alerts, tooltip text, battery panel placement.
- Trackpad: driver status, install and remove exit codes, driver settings encoding, battery replies, gesture
  presets and their registry and system settings mapping.
- Globe key driver: the FnMapping value is read exactly as the driver reads it; the driver's own tests are in
  [keyboard-driver.md](keyboard-driver.md).
- The admin logon task: its XML and the schtasks arguments.
- Magic Mouse touch report parsing.

## On a PC without Apple devices

The app builds with no warnings, starts, installs its keyboard hook and Raw Input, shows the settings window and tray
icon, passes other keyboards through untouched, and `--unregister` removes autostart.
