#!/bin/sh
set -eu
# Run only a known installed application. Never quit an existing session.
show_error() {
  printf '%s\n' "$1" >&2
  if [ "${check:-}" != yes ]; then
    /usr/bin/osascript -e 'on run argv' -e 'display alert "WorkDirect" message (item 1 of argv)' -e 'end run' "$1"
  fi
  exit 1
}
check=no
if [ "${1:-}" = --check ]; then check=yes; fi
exe=''
for root in /Applications "$HOME/Applications"; do
  app="$root/ChatGPT.app"
  if [ -x "$app/Contents/MacOS/ChatGPT" ] && [ -d "$app/Contents/Frameworks/Electron Framework.framework" ]; then
    exe="$app/Contents/MacOS/ChatGPT"; break
  fi
done
[ -n "$exe" ] || show_error 'Install the new ChatGPT desktop app in Applications. Classic is unsupported.'
if [ "$check" = yes ]; then printf 'ChatGPT desktop detected.\n'; exit 0; fi
if /usr/bin/pgrep -u "$(id -u)" -x ChatGPT >/dev/null; then
  show_error 'Save your work, choose ChatGPT > Quit (Command-Q), then reopen WorkDirect.'
fi
/usr/bin/osascript -e 'display dialog "Launch ChatGPT without the app proxy? Services may see your IP. Use only where permitted.\n\nاجرای مستقیم ممکن است آی‌پی شما را به سرویس‌ها نشان دهد.\n\nhosseinsabeti.ir" with title "WorkDirect" buttons {"Cancel", "Launch"} default button "Launch" cancel button "Cancel"' >/dev/null || exit 0
export NO_PROXY="${NO_PROXY:+$NO_PROXY,}localhost,127.0.0.1,::1,chatgpt.com,.chatgpt.com,openai.com,.openai.com"
/usr/bin/open -a "$app" --args --no-proxy-server
# macOS may reuse an existing process. Never report network success from a flag.
for i in 1 2 3 4 5 6 7 8; do
  if /bin/ps -U "$(id -un)" -o command= | /usr/bin/grep -F "$exe " | /usr/bin/grep -v -e '--type=' -e '/grep ' | /usr/bin/grep -q -e ' --no-proxy-server'; then
    printf 'Direct launch flag detected. Send a message in Work to verify.\n'; exit 0
  fi
  sleep 1
done
show_error 'Could not verify the launch flag. Check the app and try a fresh Work conversation.'
