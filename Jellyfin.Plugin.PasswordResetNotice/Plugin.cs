using Jellyfin.Plugin.PasswordResetNotice.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.PasswordResetNotice;

/// <summary>
/// Replaces the message Jellyfin shows after "Forgot Password", for servers where jfa-go sends the reset.
/// </summary>
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    public static Plugin? Instance { get; private set; }

    /// <inheritdoc />
    public override string Name => "Password Reset Notice";

    /// <inheritdoc />
    public override string Description => "Tells people to check their email after \"Forgot Password\". Requires jfa-go.";

    /// <inheritdoc />
    public override Guid Id => Guid.Parse("ee77f45f-7d4a-496c-9b6f-22cb1730cc08");

    /// <inheritdoc />
    public IEnumerable<PluginPageInfo> GetPages()
    {
        yield return new PluginPageInfo
        {
            Name = Name,
            EmbeddedResourcePath = $"{GetType().Namespace}.Web.configPage.html"
        };
    }
}
