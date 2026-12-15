# WorkDirect

**[Download for Windows x64](https://github.com/sabeti01/WorkDirect/releases/latest/download/WorkDirect-win-x64.zip)** · [راهنمای فارسی](README.fa.md) · [Release history](https://github.com/sabeti01/WorkDirect/releases)

WorkDirect opens the installed ChatGPT Windows app with a direct connection preference. Try it if ChatGPT works on your network but the desktop app keeps trying to reach a disconnected local proxy. You can leave Windows proxy settings and other apps alone.

![English interface showing the detected launch option](workdirect-en.png)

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

## Privacy and scope

The launcher has no telemetry, server or network probes. It reads local package registration and checks ChatGPT process paths and command lines in your session using WMI. It never requests credentials, reads chat content or force-closes the app. Sign-in is opt-in and writes the WorkDirect value under the current user’s Windows Run key.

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

Independent community project. No affiliation with or endorsement by OpenAI.
