using JshRCSWebApi.Infrastructure.Filter;
[Microsoft.AspNetCore.Mvc.Route("api/[controller]/[action]")]
[RequestAndResponeLogFilter]
[ApiController]
public class BaseController : ControllerBase
{
 /*   protected readonly IHttpContextAccessor _httpContextAccessor;

    public BaseController(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }*/



}