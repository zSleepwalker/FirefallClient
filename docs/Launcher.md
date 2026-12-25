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
returns true, it displays an already-running message and returns; the external
helper's process selection is not established by this call site.

Otherwise the method combines `mFirefallInstallPath` with `system\bin`, then
combines that result with `FirefallClient.exe`. It assigns those paths to a
new process's working directory and file name, respectively. It tests
`File.Exists(Path.Combine(workingDirectory, fileName))`: a false result shows
a launch-error message and returns; a true result calls `Process.Start` and
then requests application shutdown. The process call's runtime outcome,
exceptions, platform-dependent path behavior, and the external helper's
implementation have not been observed.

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
fails, the CIL does not provide a rollback. The settings-directory helper's
result, actual filesystem effects, and platform-specific path interpretation
remain unobserved.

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

Separate forum and support handlers (`0x06000028` and `0x06000029`) pass the
literal URLs `http://www.firefall.com/community` and
`https://support.firefall.com` to `ProcessStartInfo` and `Process.Start`, then
mark their routed event handled. Those literals do not establish that the
sites remain available or were opened.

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
