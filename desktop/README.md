# WorkDirect for macOS and Linux

[Mobile companion](https://sabeti01.github.io/WorkDirect/) · [All releases](https://github.com/sabeti01/WorkDirect/releases) · [Creator](https://hosseinsabeti.ir/)

These are readable shell launchers. Review the script before running it. Use a regular user account on a network that permits direct connections. Services may see your IP. Neither launcher changes your system proxy or provides a VPN. Neither can grant access to Work or guarantee that ChatGPT will respond.

## macOS

1. Install the [new ChatGPT desktop app](https://chatgpt.com/download/) in Applications or your user Applications folder. This launcher checks for ChatGPT.app with the ChatGPT executable and Electron framework. Classic and other layouts are unsupported.
2. Save your work and press Command-Q in ChatGPT. Extract the macOS ZIP. Double-click **WorkDirect-macOS.command** and confirm the direct launch prompt. If macOS blocks an unverified download, respect the warning. No signed or notarized app is included.
3. For a read-only detection check in the extracted folder, use `sh WorkDirect-macOS.command --check`. The launcher looks for the direct flag for about eight seconds after launch. This only tests the command line.
4. Send a new message in Work. To return to normal, quit ChatGPT and start it from Applications.

## Linux

1. Install a native Chrome, Chromium or Microsoft Edge package. Snap and Flatpak launchers with restricted profile paths have not been verified. A graphical desktop is required.
2. Extract **WorkDirect-linux.zip** and open a terminal in its folder. Run `sh WorkDirect-linux.sh --check` to see which browser was found.
3. Run `sh WorkDirect-linux.sh` and confirm using the dialog or type **y** at the terminal. The browser opens chatgpt.com in a separate app window. Sign in on the official site. The web features you see depend on your account.
4. Close all windows in this dedicated profile to end the session. Your default browser profile remains separate. Cookies, sign-in state and browsing data persist in `$XDG_DATA_HOME/workdirect/profile` or `~/.local/share/workdirect/profile`. Other tabs opened inside this profile may also use direct mode. Sign out and clear profile data before removing it if necessary.

## راهنمای مک

نسخهٔ جدید ChatGPT را در پوشهٔ Applications نصب کنید و با Command-Q کاملاً ببندید. فایل ZIP را استخراج کنید. فایل WorkDirect-macOS.command را باز کنید و در صورت موافقت گزینهٔ Launch را بزنید. این نسخه اسکریپت است و امضای اپل ندارد. هشدارهای امنیتی مک را نادیده نگیرید. نسخهٔ Classic پشتیبانی نمی‌شود. برای بازگشت به حالت عادی از ChatGPT خارج شوید و آن را از Applications باز کنید.

## راهنمای لینوکس

کروم، کرومیوم یا اج را نصب کنید. فایل ZIP را استخراج کنید و در ترمینال همان پوشه دستور `sh WorkDirect-linux.sh` را اجرا کنید. پس از تأیید، سایت رسمی در پنجره و نمایه‌ای جدا باز می‌شود. اطلاعات ورود در این نمایه باقی می‌ماند. برای پایان کار همهٔ پنجره‌های همین نمایه را ببندید. امکانات حساب وب ممکن است با برنامهٔ ویندوز فرق داشته باشد.

اتصال مستقیم می‌تواند آدرس IP شما را به سرویس‌ها نشان دهد. این ابزار فقط برای شبکه‌هایی است که دسترسی مستقیم در آن‌ها مجاز است. برای بررسی اتصال، یک پیام تازه بفرستید.
