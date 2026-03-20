using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SafeVaultApp.Controllers;

[Authorize]
public class VaultController : Controller
{
    [Authorize(Roles = "User,Admin")]
    public IActionResult Data()
    {
        return View();
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Admin()
    {
        return View();
    }
}
