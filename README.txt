MATCHPOINT 2.0 — Windows WPF project

Build:
- Upload the contents of this folder to a GitHub repository (keep .github folder).
- Open Actions and run "Build MATCHPOINT Windows".
- Download artifact MATCHPOINT-Windows-x64. It contains MATCHPOINT.exe.

Requirements for local build: .NET 8 SDK, Windows.
Data note: HLTV does not provide a stable public API. The included HTML parser is best-effort; HLTV may block automated requests or change its markup. This beta currently lists match links and basic team names when present. Detailed live round events/map score feed require a reliable authorized live-data provider and are not falsely represented as implemented.
