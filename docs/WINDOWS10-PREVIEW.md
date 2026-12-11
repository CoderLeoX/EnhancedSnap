# Windows 10 compatibility (x64)

Based on the tested Windows 11 v1.1.9 release, with a Windows 10 platform baseline
of version 1809 (build 17763), including an intended compatibility path for
LTSC 2019 and LTSC 2021 (21H2, 19044). The v1.1.10 release contains all v1.1.9 behavior fixes and uses the same
x64 installer and portable ZIP for Windows 10/11. The upstream Store package
is unchanged.

Windows App SDK 1.8 supports this platform baseline. Microsoft servicing/support
depends on the Windows edition and release lifecycle. This does not guarantee
all Enhanced Snap features have been validated on Windows 10.

The MSI checks the 64-bit registry build number; the runtime checks the same
minimum. Windows 10 uses a system title bar, solid popup and group surfaces,
and system window corners instead of Windows 11 visual effects. The settings
size persistence, larger layout cards, optional gap fill and held-drag restore
mechanics remain in place.

## Desktop acceptance
- Confirm winver reports build 17763 or higher and System type is 64-bit.
- Prefer the portable ZIP first; confirm the engine and Settings open.
- Test the MSI install, settings-window resizing/reopen, drag-to-top with
  several custom layouts, disable automatic gap filling, then drag a newly
  snapped window out while holding the button; size and grip should restore
  without oscillation.
- Quit and verify the original Windows Snap behavior is restored.

CI builds and unit-tests the package on a Windows build host. Manual validation passed on Windows 10 Enterprise 2004 (19041.508). Other
older builds remain compatibility targets and need desktop validation.
