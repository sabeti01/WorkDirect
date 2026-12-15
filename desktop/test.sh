#!/bin/sh
set -eu
cd "$(dirname "$0")"
sh -n WorkDirect-linux.sh
sh -n WorkDirect-macOS.command
temp=$(mktemp -d)
export HOME="$temp/Home User"
mkdir -p "$HOME" "$temp/bin"
case "$(uname)" in
  Darwin)
    if sh WorkDirect-macOS.command --check; then exit 1; fi
    root="$HOME/Applications/ChatGPT.app/Contents"
    mkdir -p "$root/MacOS" "$root/Frameworks/Electron Framework.framework"
    touch "$root/MacOS/ChatGPT"; chmod +x "$root/MacOS/ChatGPT"
    sh WorkDirect-macOS.command --check
    /usr/bin/osascript -e 'return "AppleScript available"'
    ;;
  Linux)
    export XDG_DATA_HOME="$HOME/Test Data" PATH="$temp/bin:$PATH"
    printf '%s\n' '#!/bin/sh' 'printf "%s\\n" "$@"' > "$temp/bin/google-chrome-stable"
    chmod +x "$temp/bin/google-chrome-stable"
    sh WorkDirect-linux.sh --check
    sh WorkDirect-linux.sh --launch > "$temp/actual"
    grep -Fx -- "--user-data-dir=$XDG_DATA_HOME/workdirect/profile" "$temp/actual"
    grep -Fx -- '--no-proxy-server' "$temp/actual"
    grep -Fx -- '--app=https://chatgpt.com/' "$temp/actual"
    test -d "$XDG_DATA_HOME/workdirect/profile"
    ;;
esac
