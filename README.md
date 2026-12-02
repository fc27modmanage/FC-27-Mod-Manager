# FC 27 Mod Manager (`2.1.2`)

Frostbite package manager for **EA Sports FC 27** and **FC 26** built around the FIFA Editing Toolsuite. Handles `.fifamod` imports, load-order conflict resolution, career kit packs, and SDK cache refreshes after Title Updates.

<p align="center">
<img width="1665" height="944" alt="images1" src="https://github.com/user-attachments/assets/0783ca8e-534c-42df-a355-b7837371e2c4" />
<img width="1920" height="1080" alt="images2" src="https://github.com/user-attachments/assets/545f8764-cf76-46c4-9de8-d8c1424f4d23" />


## Supported Package Layers

- **`.fifamod` Archives** — Base gameplay, UI, and database overrides sorted top-to-bottom in the conflict view.
- **Career & Squad Profiles** — Custom rosters, league structures, and stadium turf presets applied ahead of live tuning.
- **Face, Kit & Boot Packs** — Texture and head-model bundles merged into a parallel EBX cache directory.

<p align="center">
<img width="447" height="447" alt="images3" src="https://github.com/user-attachments/assets/a6345f75-c831-4450-b26b-2edc04ff42dd" />

<img width="640" height="360" alt="images4" src="https://github.com/user-attachments/assets/3a52661f-6f27-4614-9e03-bd876d546188" />

## Setup & Title Update Check

1. Extract `FC-27-Mod-Manager.zip` and start `FIFAModManager.exe`.
2. Point the launcher to your installed EA Sports FC 27 or FC 26 game directory.
3. Import `.fifamod` archives, verify priority order, and click **Apply & Launch**.
4. Validate your load-order manifest locally with the included C# checker:

```powershell
dotnet run --project FcModCheck.csproj -- configs/load_order.json
```

<p align="center">
<img width="1300" height="372" alt="images5" src="https://github.com/user-attachments/assets/4b9f602e-0187-44ba-961f-36d324baa745" />


## Title Update Note

Major EA patches shift internal Frostbite SDK offsets. After any Title Update, trigger an executable rescan inside 2.1.2 so the EBX cache regenerates cleanly before re-enabling older mods.
