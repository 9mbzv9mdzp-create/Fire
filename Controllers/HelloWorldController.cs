
namespace JshRCSWebApi.API.Controllers
{
    public class HelloWorldController : BaseController
    {

        /// <summary>
        /// 你好世界
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ApiResult> SayHello()
         => await Task.Run(() => ApiResult.Success("Hello World"));
       /* public HelloWorldController(IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
        }*/
    }
}
