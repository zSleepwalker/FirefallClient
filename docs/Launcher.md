# Launcher installation and client launch

## Evidence and scope

These are static CIL observations from the supplied `Launcher.exe`, SHA-256
`267b48f9e14b4bbd140e0002ff04982963a869f9dfd641db8e1a538233c8c4f7`,
MVID `45c3a007-f3ce-4e81-aca8-714f284f9ad3`. Method and string tokens below
are specific to this build. REA managed metadata and member Evidence parents:
`ev_44900f7e7e5baeb646b1c0d305ce4f2e77356691e9b656d504bb658b231e8382`
and `ev_4846911b84a790348081d0744fb84b5473502dada2c4044b3a8192628cc9c45a`.
The session export is `files/launcher-metadata.json`. No assembly was loaded
or executed.

## Installation path

`Launcher.MainWindow.GetFirefallInstallLocation` (`0x0600001b`) lowercases the
executing assembly's location using `ToLowerInvariant`, then calls `Replace`
to remove `launcher.exe` and `\system\bin` in that order. These are string
replacements, not verified suffix removals. If the resulting directory exists
and contains `system/bin/FirefallClient.exe`, the method returns it through
its output parameter and returns true. If `.wedge` also exists there, it sets
`mIsRunningLocal` to true.

Otherwise it calls `DeploymentCommon.BuildInformation.GetInstallLocation`.
It accepts a nonempty existing directory containing `system/bin/Launcher.exe`,
returns it through the output parameter and returns true. If that check fails,
it assigns null and returns false. The fallback tests for the launcher, not
the client; this method alone does not establish that the client exists there.
The `MainWindow` constructor calls this method and takes a separate
missing-installation path when it returns false.

## Launch button

`LaunchButtonClicked` (`0x06000018`) calls
`DeploymentCommon.Utils.AreProcessesRunning(true, new string[0])`. If the call
returns true, it displays an already-running message and returns.

The supplied `DeploymentCommon.dll` helper (`0x06000121`, Evidence parent
`ev_a1f8827903024a6aab6df832960185e97ed56352844c4438cd2d771e8c20a18c`,
session export `files/deployment-utils.json`) checks running process names
when its first argument is true. It removes the extension from the literal
`FirefallClient.exe`, lowercases it, enumerates `Process.GetProcesses`, and
returns true if a lowercased `ProcessName` contains that string. It then
checks each supplied mutex name; the launch call supplies none. No exception
handler is recorded in this method. The actual process list and runtime
outcome remain unknown.

Otherwise the method combines `mFirefallInstallPath` with `system\bin`, then
combines that result with `FirefallClient.exe`. It assigns those paths to a
new process's working directory and file name, respectively. It tests
`File.Exists(Path.Combine(workingDirectory, fileName))`: a false result shows
a launch-error message and returns; a true result calls `Process.Start` and
then requests application shutdown. The process call's runtime outcome,
exceptions, and platform-dependent path behavior have not been observed.

`Launcher.App.Main` (`0x06000004`) constructs `App`, calls
`InitializeComponent`, and calls `Application.Run`; this is static entry
point control flow, not evidence that the launcher was run.

## Cache-clearing actions

The texture and web cache handlers (`0x06000022` and `0x06000023`) obtain
`DeploymentCommon.BuildInformation.GetInstalledSettingsDirectory`, combine it
with `cache\vt` and `awesomium\Cache` respectively, and pass the result to
`DeleteAndReplaceDir` (`0x06000024`) with labels `texture` and `web`.
The helper returns without action if either argument is null or empty, or if
the directory does not exist. Otherwise it sets the window cursor to wait,
calls `Directory.Delete(path, true)`, recreates the directory, and logs
success. It catches `System.Exception` and logs the exception message; a
finally handler resets the cursor to null. If deletion succeeds but recreation
fails, the CIL does not provide a rollback. Actual filesystem effects and
platform-specific path interpretation remain unobserved.

The supplied `DeploymentCommon.dll` (SHA-256
`33848e8ca80dfad7b6883d5a57fc55834411e574cee6467c753b77ad4523dae0`,
MVID `9a19c628-11c0-4cb9-b06d-1f65fa18b4a3`) implements the settings helper.
REA member Evidence parent:
`ev_6c195fb3304e1671ec61703bf128f92560dfb64af095b65d8ed00f83e322c8c7`;
session export: `files/deployment-buildinformation.json`. Its
`GetInstalledSettingsDirectory` (`0x06000033`) returns
`Instance.UserSpecifiedSettingsDirectory` unless that result is null, in
which case it reads registry value `SettingsDirectory`. A non-null empty
string does not trigger that particular fallback.

The user-specified getter checks the installed version, installation directory
and `firefall.ini`, then looks for section `FilePaths`, key `WritePath`. If
those checks fail, it returns the default settings directory. On the INI path
it lowercases the value, conditionally replaces `%localappdata%` on Windows
XP, expands environment variables, removes double quotes, changes backslashes
to slashes, and takes the portion before the first semicolon when present.
The default combines the local-application-data folder with
`Red 5 Studios\{0}`, substituting the display product identifier with spaces
replaced by underscores. The registry helper opens
`HKLM\Software\Red 5 Studios\{product identifier}\` and returns the named
value only if it is a string. `Instance` initialization also calls a JSON
download helper on its uncached path; no network request was performed during
this analysis. Runtime configuration, registry values and returned paths are
unknown.

The same DLL's `GetInstallLocation` (`0x06000031`) first checks the WPF
application property `installDir` and uses it when it is a nonempty string;
otherwise it reads the `InstallLocation` registry value through the helper
above. For either nonempty result, it calls `Replace(" --culture", "")` before
returning it. This is a literal replacement, not a general command-line parser.

## Embedded browser navigation

The player-guide, patch-notes and community handlers (`0x06000025` through
`0x06000027`) set `mBrowserNavigationRequested` and assign the embedded
browser a URI returned by the corresponding `DeploymentCommon.BuildInformation`
helper. `WebBrowserOnNavigating` (`0x0600000d`) checks that flag: when false,
it cancels the navigation and calls `Process.Start` with the event URI's string;
on the normal return path it clears the flag. When true it skips that cancel
and process-start path, then clears the flag. `OnWindowLoaded` references the
handler. The flag is not an origin or URI check in this method, and actual
navigation, external process handling, helper-returned URLs and exceptions
remain unobserved.

`OnWindowLoaded` (`0x0600000c`) sets the newly constructed browser's source
to the community URI before attaching `WebBrowserOnNavigating`; the CIL order
alone does not establish when the navigation event fires.

Separate forum and support handlers (`0x06000028` and `0x06000029`) pass the
literal URLs `http://www.firefall.com/community` and
`https://support.firefall.com` to `ProcessStartInfo` and `Process.Start`, then
mark their routed event handled. Those literals do not establish that the
sites remain available or were opened.

## Promotional banner rotation

`OnWindowLoaded` obtains promotions through `BuildInformation.GetBanners`,
creates an image and a radio button for each returned entry, and registers
checked and click handlers. It creates a `System.Threading.Timer` with a
zero due time and a 7,500 ms period. The timer callback
`<OnWindowLoaded>b__f` (`0x06000031`) first clears and honors
`ignoreTimerExpiration`; otherwise it returns for an empty button list or
dispatches selection of the next index, wrapping the last index to zero.

The button click handler sets that flag and calls `Timer.Change(0, 7500)`.
The checked handler updates `mBannerIndex`; when the button's tagged content
is an image, it starts a half-second fade-out on the banner host, whose
completion switches the host's child and begins a half-second fade-in. Timing,
callback ordering, promotion data, image loading and actual interactions remain
unobserved; the CIL does not by itself establish race-free timer behavior.

## Version check

`CheckForUpdateAsync` (`0x06000011`) returns immediately if
`mUpdateCheckPerformed` is already true; otherwise it sets the flag, initializes
the result to false, and calls `IsPatchAvailableAsync` (`0x06000014`). The
latter returns false for `mIsRunningLocal`. Otherwise, a null installed
version or patch level returns true; when both are non-null, it returns true
if either differs from the corresponding `BuildInformation.Instance` value.
This is a version comparison, not evidence that a download succeeded.

The caller catches `System.Exception` from that check and dispatches a message
box containing the exception message; the result remains false. If dispatch
returns normally, it dispatches patch state for true and launch state for
false. Their delegates hide the progress bar and show the patch or launch
button and patch-information label. Actual displayed state, registry values,
remote metadata and exception behavior remain unobserved.

At the end of `OnWindowLoaded`, a present, true `ForceCheck` application
property causes `PerformForceCheck` and an immediate return. Otherwise it
queues `CheckForUpdateAsync` to the thread pool. Queue admission and actual
execution have not been observed.

## Compiled window connections

The embedded `Launcher.g.resources` contains `mainwindow.baml`, SHA-256
`420991d517f57f8fef58c9d8ac29f23156eaf4c688359434ddfcef8e88a6deaa`.
REA decoded its complete 325-element tree as `Launcher.MainWindow`
(`ev_c1cae81ebf06c877d57809fd2d39ddc03dfe4d1d62d7965e2b040286cda09cb2`;
session export `files/launcher-baml-evidence.json`). Static BAML connection IDs
and the connector method's CIL switch agree on these bindings:

- Menu IDs 8, 9 and 10 are labeled `Check/Repair Installation`, `Clear the
  streaming texture cache` and `Clear the in-game browser cache`, respectively;
  their handlers are `OnForceCheckClick`, `OnClearTextureCacheClick` and
  `OnClearAwesomiumCacheClick`.
- IDs 13 and 14 name `mLaunchButton` and `mPatchButton`, connected to their
  respective click handlers. Both have initial BAML visibility `Collapsed`;
  this does not establish their eventual runtime visibility.
- IDs 17, 18 and 19 connect radio buttons to the player-guide, patch-notes and
  community handlers.

The connector switch table was read from the matching launcher CIL at file
offset `6504` (method body IL start). Connections and initial properties are
static declarations, not observed UI interactions.

## Startup arguments

`Launcher.App.OnStartup` (`0x06000002`) initializes networking through
`DeploymentCommon.Utils.InitializeNetworking`, clears cached culture data,
and examines each WPF startup argument:

- An argument equal to `--forceCheck` using
  `StringComparison.InvariantCultureIgnoreCase` sets application property
  `ForceCheck` to true.
- An argument for which `StartsWith("--installDir")` is true, containing `=`
  and not ending in `=`, is split on `=`. The second element has all double
  quotes removed and is stored in application property `installDir`.
- An argument for which `StartsWith("--culture")` is true, containing `=`
  and not ending in `=`, is split on `=`. The second element is passed to the
  `CultureInfo` constructor and becomes the selected culture.

The two prefix checks use the single-argument `String.StartsWith` overload;
the code does not require `=` immediately after the prefix and does not
rejoin later `=`-separated elements. After scanning, it passes the selected
culture to `SetDefaultCulture`, sets the logger application name to
`FirefallLauncher`, and calls the base startup method. Exceptions and the
effects of the external networking helper remain unobserved.
