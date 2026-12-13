using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Rusoom.Common.Results;
using Rusoom.DTOs.Authentication.Registration;
using Rusoom.Extensions;
using Rusoom.Services.Authentication;

namespace Rusoom.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;
        public AuthController(IRegistrationService registrationService) {
            _registrationService = registrationService;
        }

        [HttpPost]
        [Route("register/request-verification")]
        public async Task<ActionResult<RegistrationVerificationResponse>> RegisterVerification([FromBody] RegistrationVerificationRequest request, CancellationToken cancellationToken)
        {
            Result<RegistrationVerificationResponse> result = await _registrationService.RequestRegistrationVerificationAsync(request, cancellationToken);

            if (!result.Success)
            {
                return this.ToProblemDetails(result.Error!);
            }
            return Ok(result.Data);
        }
       
    }
}
