# ConsoleApp1

ConsoleApp1 is the float-switch device loop. InterfaceApp1 is a second console app that reads and changes ConsoleApp1 settings while it is running. Both apps target **.NET 11** (`net11.0`).

The project previously targeted `net6.0`, which is out of support. .NET 11 (STS, released November 2026) is the current runtime. Visual Studio Community 2026 version 18.13 or later includes the .NET 11 SDK. Visual Studio 2022 cannot build `net11.0`.

## Run both apps in Visual Studio

1. Install the .NET 11 SDK, or update Visual Studio Community to version 18.13 or later.
2. Open `ConsoleApp1.sln`.
3. Right-click the solution and choose **Configure Startup Projects** (in some builds this is under **Properties**).
4. Select **Multiple startup projects**.
5. Set **ConsoleApp1** and **InterfaceApp1** to **Start**. Leave **DeviceControl.Shared** and **DeviceControl.Tests** as **None**.
6. Press F5.

Each app opens its own console window.

ConsoleApp1 still waits about 75 seconds at startup when the `RASPBERRY` symbol is defined (60 seconds, then 15 seconds) so Wi-Fi can come up. The control pipe is listening during that wait, so InterfaceApp1 can connect before the main loop starts. Changes made during the wait are already in effect when the loops start.

### Command line

From this folder, with the .NET 11 SDK on your PATH:

```bash
dotnet build
dotnet run --project ConsoleApp1.csproj
dotnet run --project InterfaceApp1/InterfaceApp1.csproj
```

Run the two `dotnet run` commands in separate terminals. Either app can start first.

```bash
dotnet test
```

## InterfaceApp1 menu

The menu stays on screen. It redraws after every entry and shows the current value of each property.

| Key | Property | What it does |
| --- | --- | --- |
| 1 | EnableEmailAlerts | When true, float-switch alerts are published |
| 2 | FloatSpeed | Seconds between float-switch checks |
| 3 | WhileSpeed | Seconds between main-loop steps |
| 4 | MyTaskDelay | How long the main loop runs before the cloud send |
| 5 | btnToggleLowIsChecked | Low float toggle |
| 6 | btnToggleMiddleIsChecked | Middle float toggle. The float loop uses this |
| 7 | btnToggleHighIsChecked | High float toggle. The float loop uses this |
| 8 | floatSwitchEmailMsg | Subject used the next time an alert email is sent, then cleared |
| 9 | TextBlockString | Status text. The float loop also writes this each pass |

- `R` or Enter refreshes the values.
- `Q` quits InterfaceApp1. ConsoleApp1 keeps running.
- Booleans accept `true`/`false`, `yes`/`no`, `on`/`off`, and `1`/`0`.
- `WhileSpeed` is a whole number from 1 to 3600. `0` is rejected so the main loop cannot spin.
- `FloatSpeed` is a number from 0.05 to 3600. `MyTaskDelay` is a number of seconds from 1 to 86400.
- Text entries can be blank to clear them, up to 500 characters. Type `cancel` to leave a value unchanged.
- A bad entry prints the reason and leaves the current value in place.

If ConsoleApp1 is not running, the menu stays up and says it is waiting. Start ConsoleApp1, then press `R`. If either app is restarted, the next menu action connects again. The apps talk over a local named pipe, `ConsoleApp1.Control`, limited to the current user. No extra install is required. Both processes have to be on the same machine.

## What the device loop does with a change

- `WhileSpeed` and `MyTaskDelay` are read on every main-loop pass.
- `FloatSpeed`, `EnableEmailAlerts`, and the three toggle properties are read on every float-switch pass.
- `floatSwitchEmailMsg` is used as the alert subject the next time an alert is sent.
- `TextBlockString` updates immediately. The float-switch loop also assigns it on each pass, so a value you type there remains until that next pass.
