using System.Text.Json;
using Jellyfin.Plugin.PasswordResetNotice.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.PasswordResetNotice;

/// <summary>Serves the script that shows the message, with the current settings filled in.</summary>
[ApiController]
[AllowAnonymous]
[Route("PasswordResetNotice")]
public class ClientScriptController : ControllerBase
{
    private const string SettingsPlaceholder = "/*SETTINGS*/{}";

    /// <summary>Gets the script. It runs on the sign-in pages, so it needs no sign-in and holds nothing private.</summary>
    /// <returns>The script.</returns>
    [HttpGet("client.js")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public ActionResult GetScript()
    {
        var config = Plugin.Instance?.Configuration;
        var type = typeof(Plugin);
        using var stream = type.Assembly.GetManifestResourceStream($"{type.Namespace}.Web.client.js");
        if (config is null || stream is null)
        {
            return NotFound();
        }

        using var reader = new StreamReader(stream);
        var settings = JsonSerializer.Serialize(new
        {
            title = config.Title,
            message = config.Message,
            nextPage = config.Method == ResetMethod.Pin ? "forgotpasswordpin" : "login"
        });

        Response.Headers.CacheControl = "no-cache";
        return Content(reader.ReadToEnd().Replace(SettingsPlaceholder, settings, StringComparison.Ordinal), "text/javascript; charset=utf-8");
    }
}
