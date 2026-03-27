using System;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Webapi.Controller;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        return Ok();
    }
}
