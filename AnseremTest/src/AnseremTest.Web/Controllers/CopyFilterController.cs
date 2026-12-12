using AnseremTest.Core;
using AnseremTest.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace AnseremTest.Web.Controllers;

/// <summary>
/// HTTP endpoint that applies the Copy filling/filtering business rule to an
/// incoming email. The controller is a thin adapter: all logic lives in
/// <see cref="CopyFilterService"/>.
/// </summary>
[ApiController]
[Route("api/copy-filter")]
public sealed class CopyFilterController : ControllerBase
{
    private readonly CopyFilterService _service;

    /// <summary>Creates the controller with the shared filter service.</summary>
    public CopyFilterController(CopyFilterService service)
    {
        _service = service;
    }

    /// <summary>
    /// Applies the Copy filling/filtering rule and returns the resulting email.
    /// </summary>
    /// <param name="email">Incoming email; only To and Copy affect the result.</param>
    /// <returns>The email with its To/Copy fields normalised and Copy updated.</returns>
    /// <response code="200">The email was processed successfully.</response>
    /// <response code="400">The request body was missing or malformed.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Email), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Email> Apply([FromBody] Email email)
    {
        var result = _service.Apply(email);
        return Ok(result);
    }
}
