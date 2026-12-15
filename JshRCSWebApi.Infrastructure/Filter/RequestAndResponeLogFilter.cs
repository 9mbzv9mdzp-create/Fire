using JshRCSWebApi.Util.Json;
using JshRCSWebApi.Util.Log;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using ServiceStack.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure.Filter
{
    public class RequestAndResponeLogFilter : ActionFilterAttribute
    {

        /// <summary>
        /// 在接口方法执行
        /// </summary>
        /// <param name="context"></param>
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var actionName = context.ActionDescriptor.DisplayName;
            if (actionName.Contains("UserController.Login"))
                return;
            var parameters = context.ActionArguments;
            string ipAddress = context.HttpContext.Connection.RemoteIpAddress.ToString();
          // LogHelper.InfoLog($"{ipAddress},请求，接口方法{actionName} 被调用，参数：{JsonHelper.ToJSON(parameters)}{Environment.NewLine}");
        }

        /// <summary>
        /// 在接口方法执行完执行
        /// </summary>
        /// <param name="context"></param>
        public override void OnResultExecuted(ResultExecutedContext context)
        {
            var actionName = context.ActionDescriptor.DisplayName;
            if (actionName.Contains("UserController.Login"))
                return;
            var result = context.Result;
            string ipAddress = context.HttpContext.Connection.RemoteIpAddress.ToString();
           // LogHelper.InfoLog($"{ipAddress},响应,接口方法 {actionName} 执行的返回值：{JsonHelper.ToJSON(result)}{Environment.NewLine}");
        }

    }
}
