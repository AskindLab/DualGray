# Working on DualGray

Read README.md, docs/CLI.md and docs/Design.md. Build with build.cmd from a clean writable checkout on Windows x64. Framework csc builds both executables without package downloads. Do not commit binaries, machine settings or desktop captures.

- Keep the primary screen unchanged when the requested target is secondary. Never infer a display from its enumeration index. Keep the GUI and the CLI mode definitions aligned.
- For a read-only check with the matching tray running, use python tests/smoke.py (Python 3). The opt-in --exercise-secondary test visibly changes the secondary display. Run only with permission on a stable two-screen setup. It checks repeated sets, vibrance, black/white pixels, other-screen state, and restores the saved mode in finally. Do not publish screenshots of unrelated windows.
- Verify Ctrl+Alt+1 and tray exit manually after UI changes. Test mixed DPI, moving windows, a new window closing and the NVIDIA performance overlay. Report untested configurations. Do not treat JSON success as proof of visual output.
- For a release, package matching EXEs, MIT license and documentation in a clean folder, check the archive manifest, publish its SHA-256, and verify a fresh download. Preserve existing tags and assets.
