#!/bin/sh
set -eu
umask 077
fail() {
  printf '%s\n' "$1" >&2
  if command -v zenity >/dev/null 2>&1; then zenity --error --text="$1" || :; fi
  exit 1
}
[ "$(id -u)" != 0 ] || fail 'Run as your regular desktop user, without sudo.'
browser=''
for candidate in google-chrome-stable google-chrome chromium chromium-browser microsoft-edge-stable microsoft-edge; do
  if command -v "$candidate" >/dev/null 2>&1; then browser=$candidate; break; fi
done
[ -n "$browser" ] || fail 'Install a native Chrome, Chromium or Edge package and try again.'
profile="${XDG_DATA_HOME:-$HOME/.local/share}/workdirect/profile"
case "$profile" in /*) ;; *) fail 'Use an absolute XDG_DATA_HOME path.';; esac
if [ "${1:-}" = --check ]; then printf 'Browser: %s\n' "$browser"; exit 0; fi
if [ "${1:-}" != --launch ]; then
  msg='Open chatgpt.com in a separate browser profile without the browser proxy? Sites may see your IP. Sign-in data stays in this profile. Use only where permitted.'
  case "${LANG:-}" in fa*) msg='چت‌جی‌پی‌تی در نمایه‌ای جدا و بدون پروکسی مرورگر باز شود؟ سایت‌ها ممکن است آی‌پی شما را ببینند. اطلاعات ورود در این نمایه می‌ماند.';; esac
  if command -v zenity >/dev/null 2>&1; then
    zenity --question --title=WorkDirect --text="$msg" || exit 0
  elif [ -t 0 ]; then
    printf '%s [y/N] ' "$msg"; read -r answer; case "$answer" in y|Y) ;; *) exit 0;; esac
  else fail 'Run from a terminal or install Zenity.'; fi
fi
mkdir -p "$profile"
exec "$browser" "--user-data-dir=$profile" --no-proxy-server --no-first-run --no-default-browser-check --app=https://chatgpt.com/
