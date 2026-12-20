using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Jellyfin.Plugin.PasswordResetNotice;

/// <summary>
/// Adds the plugin's script to the web client's index.html as it is sent. The file on disk is never changed,
/// so there is nothing to restore after an update or an uninstall.
/// </summary>
public class ScriptTagFilter : IStartupFilter
{
    // Relative to /web/, so it also works when Jellyfin has a base URL.
    private const string ScriptPath = "../PasswordResetNotice/client.js";

    /// <inheritdoc />
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use(InvokeAsync);
        next(app);
    };

    private static bool IsIndexPage(HttpRequest request)
        => HttpMethods.IsGet(request.Method)
            && request.Path.Value is { } path
            && (path.EndsWith("/web/", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/web/index.html", StringComparison.OrdinalIgnoreCase));

    private static async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (!IsIndexPage(context.Request))
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        // Ask for the whole page as plain text: not compressed, not partial, and not "unchanged since last time".
        var requestHeaders = context.Request.Headers;
        requestHeaders.Remove("Accept-Encoding");
        requestHeaders.Remove("Range");
        requestHeaders.Remove("If-None-Match");
        requestHeaders.Remove("If-Modified-Since");

        var responseBody = context.Response.Body;
        using var page = new MemoryStream();
        context.Response.Body = page;
        try
        {
            await next(context).ConfigureAwait(false);
        }
        finally
        {
            context.Response.Body = responseBody;
        }

        var response = context.Response;
        var bytes = page.ToArray();
        if (response.StatusCode == StatusCodes.Status200OK
            && response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true
            && response.Headers.ContentEncoding.Count == 0
            && AddScriptTag(Encoding.UTF8.GetString(bytes)) is { } changed)
        {
            bytes = Encoding.UTF8.GetBytes(changed);
            response.ContentLength = bytes.Length;

            // These describe the file on disk, not the page being sent.
            response.Headers.Remove("ETag");
            response.Headers.Remove("Last-Modified");
        }

        if (bytes.Length > 0)
        {
            await responseBody.WriteAsync(bytes, context.RequestAborted).ConfigureAwait(false);
        }
    }

    private static string? AddScriptTag(string html)
    {
        var headEnd = html.IndexOf("</head>", StringComparison.OrdinalIgnoreCase);
        return headEnd < 0 ? null : html.Insert(headEnd, $"<script defer src=\"{ScriptPath}\"></script>");
    }
}
