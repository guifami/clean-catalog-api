using System.Text.RegularExpressions;
using CleanCatalog.Web.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CleanCatalog.Tests;

/// <summary>Opens pages and fills in their forms, keeping the cookies and following the redirects.</summary>
internal sealed partial class Browser(WebApplicationFactory<HomeController> web)
{
    private readonly HttpClient _client = web.CreateClient();

    public HttpStatusCode Status { get; private set; }

    public string Path { get; private set; } = string.Empty;

    /// <summary>The page, with "&amp;#xE7;" and the like already as the person sees them.</summary>
    public string Page { get; private set; } = string.Empty;

    public async Task OpenAsync(string path) => await ShowAsync(await _client.GetAsync(path));

    /// <summary>Sends the form of the page that is open, changing only the given fields.</summary>
    public async Task SubmitAsync(params (string Name, string Value)[] changes)
    {
        var form = LastForm().Match(Page).Value;
        var fields = Inputs().Matches(form)
            .Select(input => (
                Name: Name().Match(input.Value).Groups[1].Value,
                Value: Value().Match(input.Value).Groups[1].Value))
            .ToList();
        if (Choice().Match(form) is { Success: true } choice)
        {
            fields.Add(("CategoryId", choice.Groups[1].Value));
        }

        // Only "__Invariant" can repeat: it lists the fields that always use a point for the cents.
        fields.RemoveAll(field => changes.Any(change => change.Name == field.Name));
        fields.AddRange(changes);
        var action = Action().Match(form) is { Success: true } match ? match.Groups[1].Value : Path;
        await ShowAsync(await _client.PostAsync(
            action, new FormUrlEncodedContent(fields.Select(field => KeyValuePair.Create(field.Name, field.Value)))));
    }

    public async Task PostWithoutTokenAsync(string path) =>
        await ShowAsync(await _client.PostAsync(path, new FormUrlEncodedContent([])));

    public async Task LogInAsync(string email, string password = Servers.Password, string page = "/Account/Login")
    {
        await OpenAsync(page);
        await SubmitAsync(("Email", email), ("Password", password));
    }

    /// <summary>The number of what the list shows with this name.</summary>
    public string IdOf(string name)
    {
        var item = Page.Split("/Details/").Skip(1).First(part => part.Contains($">{name}<", StringComparison.Ordinal));
        return item[..item.IndexOf('"', StringComparison.Ordinal)];
    }

    private async Task ShowAsync(HttpResponseMessage response)
    {
        Status = response.StatusCode;
        Path = response.RequestMessage!.RequestUri!.PathAndQuery;
        // Prices have a special space that never breaks the line.
        Page = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()).Replace('\u00a0', ' ');
    }

    // The first form of a page can be the one that logs out, so the last one is the one that matters.
    [GeneratedRegex("<form(?!.*<form).*</form>", RegexOptions.Singleline)]
    private static partial Regex LastForm();

    [GeneratedRegex("<input[^>]+name=[^>]+>")]
    private static partial Regex Inputs();

    [GeneratedRegex(" name=\"([^\"]+)\"")]
    private static partial Regex Name();

    [GeneratedRegex(" value=\"([^\"]*)\"")]
    private static partial Regex Value();

    [GeneratedRegex("<option selected=\"selected\" value=\"(\\d+)\"")]
    private static partial Regex Choice();

    [GeneratedRegex("<form[^>]+action=\"([^\"]+)\"")]
    private static partial Regex Action();
}
