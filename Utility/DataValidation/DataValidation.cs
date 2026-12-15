
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace JshRCSWebApi.API.Utility.DataValidation
{
    public static class DataValidation
    {
        public static void AddDataValidation(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = actionContext =>
                {
                    //获取验证失败的模型字段 
                    var errors = actionContext.ModelState
                        .Where(s => s.Value != null && s.Value.ValidationState == ModelValidationState.Invalid)
                        .SelectMany(s => s.Value!.Errors.ToList())
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    var result = new ApiResult();
                    result.code = (int)ResultCode.CUSTOM_ERROR;
                    if (errors.FirstNonDefault().Contains("The JSON"))
                    {
                        result.msg = "Json格式异常，请检查Json字符串";
                        result.data = "";
                    }
                    else
                    {
                       result.msg = "数据验证不通过！";
                       result.data = errors;
                    }
                    return new BadRequestObjectResult(result);
                };
            });
        }
    }
}
