# 💧 Hydration Assistant — Project Documentation

A friendly Windows desktop app. Every so often, a cute animated water‑drop character
slides up from the bottom‑right corner and asks **"Have you drunk water?"** with **Yes / No**
buttons. It stays on top of every app, never steals your typing focus, remembers your
answers in a database, and starts automatically with Windows.

This document explains **what the app does**, **how the code is organized**, and **how everything
works together** — in very simple words.

---

## 1. What it does (features)

| # | Feature | In simple words |
|---|---------|-----------------|
| 1 | Timed reminder | A character slides in from the bottom‑right every 30 / 45 / 60 / 120 minutes. |
| 2 | Question | It asks: **"💧 Have you drunk water?"** |
| 3 | Two buttons | **Yes ✅** and **No ❌** |
| 4 | If **Yes** | Character smiles, does a happy bounce, says *"Great! Keep yourself hydrated."*, then hides after 3 seconds. |
| 5 | If **No** | Character says *"Please drink a glass of water now."* and waits until you click **OK, I drank it** — then hides. |
| 6 | Always on top | Appears above browsers, VS Code, Word, etc. |
| 7 | No focus stealing | It never grabs the keyboard while you type. |
| 8 | Works when minimized | It lives in the system tray and keeps reminding. |
| 9 | Auto start | Launches by itself after Windows restarts. |
| 10 | History | Every answer is saved in a **SQLite** database. |
| 11 | Change interval | Pick 30 min / 45 min / 1 hour / 2 hours in Settings. |
| 12 | Dark mode | Light, Dark, or follow Windows. |
| 13 | Idle animation | The character **blinks** and **breathes** on its own. |
| 14 | Transparent | No window box — only the character + speech bubble show. |
| 15 | GPU animation | Smooth motion using WPF's hardware‑accelerated engine. |
| 16 | MVVM | Clean architecture (UI separated from logic). |

---

## 2. Technology used

- **Language:** C#
- **UI framework:** WPF (.NET 8) — great for transparent, animated, GPU windows.
- **Architecture:** MVVM (Model – View – ViewModel).
- **Database:** SQLite (via `Microsoft.Data.Sqlite`).
- **Tray icon:** Windows Forms `NotifyIcon` (only used for the tray menu).
- **Windows APIs:** `user32.dll` (to stay on top and avoid stealing focus), Registry (auto‑start + dark mode).

---

## 3. Folder & file structure

```text
HydrationAssistant/
├── HydrationAssistant.csproj      # Project settings + NuGet packages
├── app.manifest                   # Per‑monitor DPI awareness
├── App.xaml / App.xaml.cs         # App start‑up (the "composition root") + tray icon
│
├── Mvvm/                          # Tiny MVVM building blocks (no external library)
│   ├── ObservableObject.cs        # Lets ViewModels notify the UI when values change
│   ├── RelayCommand.cs            # Turns a method into a button command
│   └── AsyncRelayCommand.cs       # Same, but for async (await) methods
│
├── Models/                        # Plain data (no logic)
│   ├── ReminderState.cs           # Mood: Asking / Happy / Nagging …
│   ├── AppTheme.cs                # System / Light / Dark
│   ├── AppSettings.cs             # Saved preferences (interval, theme, autostart)
│   └── ReminderRecord.cs          # One history row
│
├── Interop/
│   └── NativeMethods.cs           # Windows (Win32) calls: stay‑on‑top + no‑focus‑steal
│
├── Services/                      # The "brains" — reusable logic
│   ├── ISettingsService.cs / SettingsService.cs      # Load/save settings.json
│   ├── IThemeService.cs / ThemeService.cs            # Switch Light/Dark
│   ├── IAutoStartService.cs / AutoStartService.cs    # Registry Run key (start with Windows)
│   ├── IHistoryService.cs / HistoryService.cs        # Save answers to SQLite
│   ├── IReminderScheduler.cs / ReminderScheduler.cs  # The timer (fires every interval)
│   └── IOverlayController.cs / OverlayController.cs   # Shows the character window
│
├── ViewModels/                    # The link between UI and logic
│   ├── ReminderViewModel.cs       # Question, buttons, Yes/No logic
│   └── SettingsViewModel.cs       # Settings screen logic
│
├── Views/                         # The screens (XAML)
│   ├── ReminderWindow.xaml/.cs    # The transparent character overlay
│   └── SettingsWindow.xaml/.cs    # The settings screen
│
├── Controls/
│   └── CharacterView.xaml/.cs     # The animated water‑drop character
│
└── Themes/
    ├── Light.xaml                 # Colors for light mode
    └── Dark.xaml                  # Colors for dark mode
```

**Data is stored here (created automatically):**
`C:\Users\<you>\AppData\Roaming\HydrationAssistant\`
- `settings.json` → your preferences
- `history.db` → the SQLite history database

---

## 4. The MVVM idea (in one picture)

MVVM keeps three things separate so the code stays clean and testable:

```mermaid
flowchart LR
    subgraph View["VIEW (what you see)"]
        RW["ReminderWindow.xaml<br/>CharacterView.xaml"]
    end
    subgraph VM["VIEWMODEL (the go‑between)"]
        RVM["ReminderViewModel"]
    end
    subgraph M["MODEL + SERVICES (the brains + data)"]
        SVC["Scheduler, Settings,<br/>Theme, AutoStart, History"]
        DB[("SQLite / settings.json")]
    end

    RW <-->|"data binding<br/>(Message, buttons)"| RVM
    RVM -->|"calls"| SVC
    SVC --> DB
```

- **View** = the pretty screen (XAML). It only *shows* things and forwards button clicks.
- **ViewModel** = decides *what* to show and *what* happens on a click. No UI code.
- **Model/Services** = timers, database, settings — the real work.

---

## 5. How the whole app works (main flow)

```mermaid
flowchart TD
    A["Windows starts"] --> B["App auto‑launches<br/>(Registry Run key)"]
    B --> C["App.xaml.cs sets everything up<br/>+ shows tray icon (no window yet)"]
    C --> D["ReminderScheduler timer starts"]
    D --> E{"Interval passed?<br/>(e.g. 1 hour)"}
    E -- "not yet" --> D
    E -- "yes" --> F["OverlayController.ShowReminder()"]
    F --> G["ReminderWindow slides in<br/>from bottom‑right"]
    G --> H["Character asks:<br/>💧 Have you drunk water?"]

    H --> I{"User clicks"}
    I -- "Yes ✅" --> J["Smile + happy bounce<br/>Save 'Yes' to SQLite<br/>Say 'Great!'<br/>Hide after 3s"]
    I -- "No ❌" --> K["Save 'No' to SQLite<br/>Say 'Please drink now'<br/>Show 'OK, I drank it'"]
    K --> L{"User confirms?"}
    L -- "OK ✔" --> M["Save 'ConfirmedAfterNo'<br/>Hide"]
    J --> D
    M --> D
```

**Tray menu (bottom‑right of taskbar):**
- **Remind me now** → show the character immediately
- **Settings…** → open the settings screen
- **Exit** → close the app completely

---

## 6. What happens on a click (step‑by‑step)

```mermaid
sequenceDiagram
    participant U as User
    participant V as ReminderWindow (View)
    participant VM as ReminderViewModel
    participant H as HistoryService (SQLite)

    Note over V: Character slides in and asks the question
    U->>V: Click "Yes ✅"
    V->>VM: YesCommand runs
    VM->>H: Save answer = "Yes"
    VM->>V: State = Happy, Message = "Great!"
    V-->>U: Character smiles + bounces
    VM->>VM: wait 3 seconds
    VM->>V: CloseRequested → slide out & close
```

For **No**, the ViewModel first shows the "Please drink now" message and an **OK, I drank it**
button, and only hides **after** you confirm.

---

## 7. How each tricky requirement is solved

| Requirement | How the code does it | File |
|-------------|----------------------|------|
| Slide‑in animation | Animate a `TranslateTransform` (GPU) | `Views/ReminderWindow.xaml.cs` |
| Always on top | `WS_EX_TOPMOST` + re‑assert every second | `Interop/NativeMethods.cs`, `ReminderWindow.xaml.cs` |
| Don't steal focus | `WS_EX_NOACTIVATE` + `ShowActivated=False` | `ReminderWindow.xaml` + `.cs` |
| Transparent | `AllowsTransparency=True`, `Background=Transparent` | `ReminderWindow.xaml` |
| Runs when minimized | Lives in the tray; timer keeps ticking | `App.xaml.cs`, `ReminderScheduler.cs` |
| Auto start | Adds app to the Windows **Run** registry key | `AutoStartService.cs` |
| History | Insert a row into SQLite for every answer | `HistoryService.cs` |
| Change interval | Saved setting feeds the timer | `SettingsService.cs`, `ReminderScheduler.cs` |
| Dark mode | Swap `Light.xaml` / `Dark.xaml` color sets | `ThemeService.cs`, `Themes/` |
| Blink + breathe | Looping WPF Storyboards | `Controls/CharacterView.xaml` |
| Happy bounce | Animation started when mood = Happy | `Controls/CharacterView.xaml.cs` |
| MVVM | Views bind to ViewModels; logic in Services | whole project |

---

## 8. The timer (how "every hour" works)

- `ReminderScheduler` holds a **DispatcherTimer**.
- Its interval comes from your saved setting (30 / 45 / 60 / 120 minutes).
- When it ticks, it raises an event → `App` tells the `OverlayController` to show the character.
- If you change the interval in Settings, the timer updates instantly.
- If the PC goes to **sleep** and wakes up late, it checks the clock and reminds you soon after waking.

---

## 9. Where your data lives

- **Settings file:** `…\AppData\Roaming\HydrationAssistant\settings.json`
  ```json
  {
    "IntervalMinutes": 60,
    "Theme": "System",
    "StartWithWindows": true,
    "SoundEnabled": true
  }
  ```
- **History database (SQLite):** `…\AppData\Roaming\HydrationAssistant\history.db`

  Table `ReminderHistory`:

  | Column | Meaning |
  |--------|---------|
  | Id | Row number |
  | FiredAt | When the reminder appeared |
  | Answer | `Yes`, `No`, or `ConfirmedAfterNo` |
  | RespondedAt | When you answered |
  | Note | Optional extra text |

---

## 10. How to build & run

**Requirements:** Windows + .NET 8 SDK (or Visual Studio 2022).

```powershell
# from the project folder
dotnet build -c Debug        # compile
dotnet run                   # run
```

Or open `HydrationAssistant.sln` in Visual Studio and press **F5**.

When it runs, look for the **tray icon** near the clock. Right‑click it for **Remind me now**,
**Settings**, and **Exit**. (There is no normal window — that's on purpose.)

---

## 11. Quick glossary

- **WPF** – Microsoft's UI toolkit for Windows desktop apps.
- **MVVM** – a way to organize code: View (screen), ViewModel (glue), Model (data).
- **XAML** – the markup language used to design WPF screens.
- **Storyboard** – a WPF animation.
- **DispatcherTimer** – a timer that runs on the UI thread.
- **SQLite** – a tiny file‑based database.
- **Win32 / user32.dll** – low‑level Windows functions used for the always‑on‑top behavior.
- **Tray icon** – the small icon near the Windows clock.

---

## 12. How to extend it later (ideas)

- Add a **history screen** that reads `history.db` and shows a chart of your daily water answers.
- Replace the drawn character with a **Lottie** animation for richer art.
- Add **custom messages** or a **daily goal** (e.g., 8 glasses).
- Add **snooze options** (remind again in 5 minutes).

---

*Made with WPF + MVVM. Enjoy staying hydrated! 💧*
