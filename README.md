# WorkDirect for Windows, macOS, Linux, Android and iPhone

**[Open the mobile app](https://sabeti01.github.io/WorkDirect/)** · [راهنمای فارسی](README.fa.md) · [Downloads and checksums](https://github.com/sabeti01/WorkDirect/releases/tag/v1.2.0) · [hosseinsabeti.ir](https://hosseinsabeti.ir/)

Choose your platform. Desktop launchers request direct mode without changing the system proxy. The mobile app checks browser reachability and opens ChatGPT with your current network settings.

| Device | Get WorkDirect | How it works |
| --- | --- | --- |
| Windows x64 | [Windows ZIP](https://github.com/sabeti01/WorkDirect/releases/download/v1.1.0/WorkDirect-win-x64.zip) | Windows 1.1 launcher with direct flag detection and optional sign-in startup |
| macOS | [macOS ZIP](https://github.com/sabeti01/WorkDirect/releases/download/v1.2.0/WorkDirect-macOS.zip) | Experimental .command script for a compatible new ChatGPT desktop app |
| Linux | [Linux ZIP](https://github.com/sabeti01/WorkDirect/releases/download/v1.2.0/WorkDirect-linux.zip) | ChatGPT Web in a dedicated Chromium profile |
| Android | [Install from Chrome](https://sabeti01.github.io/WorkDirect/) | Open the ⋮ menu and choose **Add to Home screen** |
| iPhone & iPad | [Install from Safari](https://sabeti01.github.io/WorkDirect/) | Tap **Share → Add to Home Screen → Add** |

[macOS and Linux instructions](desktop/README.md) · [Windows setup](#first-launch)

### On a phone

Tap **Check connection** to send a cookie-free HEAD request to chatgpt.com. Any browser response, including an error page, can produce a positive result. Tap **Open ChatGPT** to use the official service. Send a message to verify your session. No login or private data is entered into WorkDirect.

The installable web app cannot change another app’s proxy, turn off VPN routing or unlock a workspace. It stores a language preference and caches its own interface for offline help. ChatGPT requires internet access. The mobile web ZIP is for HTTPS self-hosting. Phone users should use the live link above.

## Windows desktop launcher

Does ChatGPT work in your browser while the Windows app shows **ERR_PROXY_CONNECTION_FAILED** after you disconnect a local proxy? WorkDirect gives the installed ChatGPT app a fresh start in direct mode, without changing your Windows proxy settings.

The launch option covers the desktop app, including **ChatGPT Work** and the **Codex** experience inside it. WorkDirect checks how the app started. Send a message in the mode you use to verify the connection.

| [Download the ZIP](https://github.com/sabeti01/WorkDirect/releases/latest/download/WorkDirect-win-x64.zip) | Windows x64 | English & فارسی | No installer |
| --- | --- | --- | --- |

<img src="workdirect-en.png" alt="WorkDirect on Windows showing ChatGPT direct launch detection and the startup setting" width="420">

### Will it help on my PC?

| Situation | What to expect |
| --- | --- |
| A local proxy was turned off and ChatGPT still tries to use it | Try direct launch if your network permits it. |
| You want to keep proxy settings for your browser and other apps | Only the launched process and its children receive the new options. |
| Your VPN routes all device traffic, DNS fails or the service is unavailable | The launcher cannot change those conditions. |
| An organization requires its proxy, or your location is unsupported | Follow your organization’s rules and the service’s [availability policy](https://help.openai.com/en/articles/7947663-chatgpt-supported-countries). |

> **Before you run it** · Direct connections may reveal your IP address to services used by ChatGPT. The executable is unsigned. [Verify the download or build from source](#verify-and-build).

## First launch

1. Use a Windows x64 PC with .NET Framework 4.8 and the [official ChatGPT desktop app](https://chatgpt.com/download/). WorkDirect supports the packaged edition identified below.
2. Download **WorkDirect-win-x64.zip** under Releases. Extract it into a folder you plan to keep. The source code archive is for developers.
3. Run **WorkDirect.exe** as your regular user. No installer, account, API key or administrator access is required by the launcher.
4. Choose **Launch ChatGPT directly**. If ChatGPT is already running normally, click **Wait for Quit and launch direct**, save your work and use **Quit** in ChatGPT within five minutes. Closing its window may leave it running in the tray. Close WorkDirect to cancel the wait.
5. When **Direct launch detected** appears, open a fresh Work conversation and send a short message. Receiving a full response tests that session. You can close the launcher.

Select **فارسی** or **English** to switch languages. On launch the interface follows Windows language or regional settings. Persian headings use Modam and body text uses Peyda when installed. Windows fonts serve as fallbacks. Font files are excluded.

## Start at sign-in

Choose **Launch at Windows sign-in** after moving the executable to its permanent folder. Disable ChatGPT’s own startup in Windows Settings → Apps → Startup to avoid two competing launches. WorkDirect closes automatically after confirming the direct flag in sign-in mode. It does not run as a background monitor.

To undo this, open WorkDirect, select **Disable launch at sign-in**, then delete the extracted folder if desired. Restore your original ChatGPT startup preference manually. Disable startup before moving the folder. To update in place, close WorkDirect and replace the executable at the same path.

## Troubleshooting

| What you see | Next step |
| --- | --- |
| App not found | Check the packaged Windows edition. The web app, mobile apps, legacy packages and standalone CLI are outside this release. |
| Direct launch detected but Work fails | Try a regular conversation, then a new Work request. Check [service status](https://status.openai.com/) and [network requirements](https://help.openai.com/en/articles/9247338-network-recommendations-for-chatgpt-errors-on-web-and-apps). |
| Direct shortcut already in Startup | The older “ChatGPT Work - Direct.lnk” shortcut exists. Keep it, or move it out of the Startup folder before enabling the new option. |
| Another WorkDirect entry exists | Open the previous copy and disable its sign-in option first. WorkDirect will not overwrite a different command. |
| Launch unconfirmed | Wait for ChatGPT to finish starting and check again. A new desktop release may change process names or launch behavior. |
| Ordinary launch desired | Quit ChatGPT fully and reopen it from the official shortcut. |

## Frequently asked questions

**Do I need to start WorkDirect every time I open a chat?**

No. The option belongs to the running desktop process. Reopening its window keeps that process. After a full Quit, launch through WorkDirect again or use sign-in startup.

**Does this replace ChatGPT or require an API key?**

It launches the installed app. Sign in through ChatGPT as usual. Your account and workspace determine which features are available.

**Why does direct mode show as active when a response still stalls?**

The launch argument does not test DNS, authentication or long-lived WebSocket connections. Compare a short chat with a Work task, check service status and record the exact error. Repeatedly restarting the launcher will not fix a service outage.

**Can I switch back?**

Yes. Disable automatic startup in WorkDirect, quit ChatGPT and open the official app normally. No Windows proxy reset is necessary.

## Privacy and scope

The launcher has no telemetry, server or network probes. Selecting the creator link opens [hosseinsabeti.ir](https://hosseinsabeti.ir/) in your default browser. It reads local package registration and checks ChatGPT process paths and command lines in your session using WMI. It never requests credentials, reads chat content or force-closes the app. Sign-in is opt-in and writes the WorkDirect value under the current user’s Windows Run key.

The launch option applies to the **whole desktop app**, including embedded content. Services may see your direct IP address. Only use it where direct connections are allowed. A device-wide VPN or managed network may still govern traffic. Check [supported locations](https://help.openai.com/en/articles/7947663-chatgpt-supported-countries) before use. This utility provides no VPN, region change, entitlement, DNS repair or guarantee of availability.

## Verify and build

The binary is unsigned. Compare the ZIP hash with **SHA256SUMS.txt** on the same release. A checksum detects differences, but cannot independently establish publisher identity. If unsure, review the source and build locally.

```powershell
Get-FileHash .\WorkDirect-win-x64.zip -Algorithm SHA256
```

From a source checkout on Windows x64 with .NET Framework 4.8 and its C# compiler, run the following in PowerShell.

```powershell
.\build.ps1
```

Output is **bin/WorkDirect.exe**. No NuGet packages are needed. The build runs self-tests and a temporary child-process fixture. It does not start ChatGPT or change startup settings. The optional **--status** switch exits with 10 for missing, 11 for ready, 12 for normal, 13 for direct or 14 for unknown. Use Start-Process with -Wait and -PassThru to inspect ExitCode.

The launcher resolves **OpenAI.Codex_2p2nqsd0c76g0** through Windows package APIs, starts **app/ChatGPT.exe** with **--no-proxy-server** and adds localhost, loopback and ChatGPT/OpenAI domain exclusions to the child process’s **NO_PROXY** value. These are implementation details that may change. The check confirms the argument on the main process only.

[Report an issue](https://github.com/sabeti01/WorkDirect/issues) with your Windows version, app version, displayed state and reproduction steps. Remove private details and do not attach tokens, chat logs or proxy credentials.

**Created by [hosseinsabeti.ir](https://hosseinsabeti.ir/)** · Independent community project. No affiliation with or endorsement by OpenAI.
