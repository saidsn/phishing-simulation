using Microsoft.AspNetCore.Mvc;

namespace SimulationService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
}
