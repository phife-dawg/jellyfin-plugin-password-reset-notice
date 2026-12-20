using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.PasswordResetNotice.Configuration;

/// <summary>What jfa-go sends, which decides where people go after the message.</summary>
public enum ResetMethod
{
    /// <summary>jfa-go sends a link, so people go back to the sign-in page.</summary>
    Link = 0,

    /// <summary>jfa-go sends a PIN, so people go on to Jellyfin's page for entering it.</summary>
    Pin = 1
}

/// <summary>The plugin's settings.</summary>
public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>Gets or sets what jfa-go sends.</summary>
    public ResetMethod Method { get; set; } = ResetMethod.Link;

    /// <summary>Gets or sets the heading of the message.</summary>
    public string Title { get; set; } = "Check your email";

    /// <summary>
    /// Gets or sets the message, as plain text. It must not promise an email: Jellyfin gives the same answer
    /// for a username that doesn't exist, so that nobody can find out which ones do.
    /// </summary>
    public string Message { get; set; } =
        "If that username has an account here, we've sent a link to reset your password. It works for 30 minutes.\n\n"
        + "Nothing after a few minutes? Check your spam folder, and make sure you entered your username, not your email address.";
}
