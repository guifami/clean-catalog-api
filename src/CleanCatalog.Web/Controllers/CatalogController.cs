using CleanCatalog.Domain;
using Microsoft.AspNetCore.Mvc;

namespace CleanCatalog.Web.Controllers;

public abstract class CatalogController : Controller
{
    /// <summary>
    /// Runs a command when the form is valid. A rule that only the domain knows comes back to the form,
    /// next to its field.
    /// </summary>
    /// <returns>Whether the command was done.</returns>
    protected async Task<bool> TryAsync(Func<Task> command)
    {
        if (!ModelState.IsValid)
        {
            return false;
        }

        try
        {
            await command();
            return true;
        }
        catch (DomainException broken)
        {
            ModelState.AddModelError(broken.Field, broken.Message);
            return false;
        }
    }
}
