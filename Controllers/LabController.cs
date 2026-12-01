using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheVerificationTrap.Data;
using TheVerificationTrap.DTOs;

namespace TheVerificationTrap.Controllers;

[ApiController]
[Authorize]
[Route("api/lab")]
public class LabController : ControllerBase
{
    private readonly LabDataStore store;
    private readonly IConfiguration config;

    public LabController(LabDataStore s, IConfiguration c)
    {
        store = s;
        config = c;
    }

    private int Uid =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("progress")]
    public IActionResult Progress()
    {
        var p = store.GetProgress(Uid);

        return Ok(new
        {
            p.Stage1Completed,
            p.Stage2Completed,
            p.Stage3Completed,
            p.FinalFlagUnlocked,
            p.UpdatedAt
        });
    }

    [HttpGet("vault")]
    public IActionResult Vault()
    {
        var p = store.GetProgress(Uid);

        if (!p.FinalFlagUnlocked)
        {
            return StatusCode(403, new
            {
                message = "Vault is locked. Complete all lab stages first."
            });
        }

        return Ok(new
        {
            flag = config["Lab:FinalFlag"]
        });
    }

    [HttpPost("submit-flag")]
    public IActionResult SubmitFlag([FromBody] FlagSubmissionRequest request)
    {
        var p = store.GetProgress(Uid);

        if (!p.FinalFlagUnlocked)
        {
            return Conflict(new
            {
                success = false,
                message = "Complete all lab stages before submitting the flag."
            });
        }

        var expectedFlag = config["Lab:FinalFlag"];

        if (string.IsNullOrWhiteSpace(expectedFlag))
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Flag configuration is missing."
            });
        }

        var isCorrect = string.Equals(
            request.Flag.Trim(),
            expectedFlag,
            StringComparison.Ordinal
        );

        if (!isCorrect)
        {
            return BadRequest(new
            {
                success = false,
                message = "Incorrect flag."
            });
        }

        return Ok(new
        {
            success = true,
            message = "Congratulations! Flag accepted."
        });
    }
}