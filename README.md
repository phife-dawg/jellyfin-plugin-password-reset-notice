# Password Reset Notice for Jellyfin

When someone uses **Forgot Password**, Jellyfin tells them that a file was created on the server and asks for a PIN.
If [jfa-go](https://github.com/hrfee/jfa-go) sends your password resets, that is confusing: the file is for jfa-go, and
the person should be checking their email.

This plugin replaces that message with one you write.

![The new message: Check your email](docs/message.png)

**It needs jfa-go.** The plugin only changes what people see. It doesn't send anything or reset any passwords, so
without jfa-go's password resets turned on and working, nobody gets an email.

## Requirements

- Jellyfin 10.11 or 12
- jfa-go with [password resets](https://wiki.jfa-go.com/docs/pwr) turned on

## Install

1. Download the zip for your Jellyfin version: the one ending in `.11` is for 10.11, and the one ending in `.12` is for 12.
2. Create a folder named `PasswordResetNotice` in Jellyfin's `plugins` folder, and unzip the file into it. With the
   official Docker image, that folder is `/config/plugins/PasswordResetNotice/`.
3. Make sure that the user Jellyfin runs as owns the folder and the files in it, as with your other plugins. Jellyfin
   writes to `meta.json`, and Jellyfin 12 may not start if it can't.
4. Restart Jellyfin, then refresh any open Jellyfin tabs.
5. Open **Dashboard > Plugins > Password Reset Notice** and choose whether jfa-go sends **a link** or **a PIN**. The
   plugin starts with a link, but jfa-go sends a PIN unless "Use reset link instead of PIN" is on there. If the two don't
   match, people either never see the page for entering their PIN, or are asked for one that they didn't get.

If you move from Jellyfin 10.11 to 12, replace the files with the ones for 12.

## Settings

| Setting | What it does |
| --- | --- |
| What jfa-go sends | **A link** returns people to the sign-in page after the message. **A PIN** takes them to the page for entering it. It must match "Use reset link instead of PIN" in jfa-go. |
| Heading, Message | The text people see. Change it if jfa-go reaches your users some other way, such as Discord. |

The message starts with "If that username has an account here" on purpose. Jellyfin gives the same answer for a username
that doesn't exist, so that strangers can't find out which ones do.

## What else it changes

Two small things on the same form stop people from waiting for an email that was never going to come:

- Phones no longer autocorrect or capitalize the username. Jellyfin ignores capitals, but not a changed letter.
- Spaces before and after the username are removed. Jellyfin looks for exactly what was typed, so an added space means
  that no account is found and no reset is sent, with no error.

## Where it works

It works in Jellyfin's web client, and in apps that load it from your server. Apps that bring their own sign-in screen
aren't affected.

## If no email arrives

- Check that jfa-go has a contact address for the person.
- Check the username. Jellyfin doesn't report one that doesn't exist.
- Look in Jellyfin's log for "Password reset process initiated from outside the local network". Jellyfin ignores resets
  from outside your network, and this plugin doesn't change that.

## How it works

The plugin adds one script to the web client's page as Jellyfin sends it. The script sends the same request that
Jellyfin would. If anything isn't as expected, it steps aside and Jellyfin shows its own message.

No Jellyfin files are changed, so updates don't undo it. Uninstalling leaves only the plugin's settings file,
`Jellyfin.Plugin.PasswordResetNotice.xml` in `plugins/configurations`.

## Build

With the .NET 10 SDK, run `./build.sh`. The zips go to `dist/`.

## License

GPL-3.0
