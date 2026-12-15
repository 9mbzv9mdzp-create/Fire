using JshRCSWebApi.Util.FileHelper;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshWMSWeb.Util.Request
{
    public class ExternalAPI
    {
        public static string ExternalPost(string APITitle, string APIName, Dictionary<string, object> APIParameter)
        {
            string APIPath = SysConfig.Params.ExternalAPI[APITitle].APIURL;
            string APIUrl = SysConfig.Params.ExternalAPI[APITitle].APIContent[APIName];
            try
            {
                string result = HttpService.Post(APIPath + APIUrl, APIParameter);
                return result;
            }
            catch (Exception ex)
            {
                return "{" + $"msg: \"{"请求接口出错,报错信息: "}{ex.Message}\"" + "}";
            }
            
        }

        public static string ExternalGet(string APITitle, string APIName, Dictionary<string, object> APIParameter)
        {
            string APIPath = SysConfig.Params.ExternalAPI[APITitle].APIURL;
            string APIUrl = SysConfig.Params.ExternalAPI[APITitle].APIContent[APIName];

            try
            {
                string result = HttpService.Get(APIPath + APIUrl, APIParameter);
                return result;
            }
            catch (Exception ex)
            {
                return "{" + $"msg: \"{"请求接口出错,报错信息: "}{ex.Message}\"" + "}";
            }
        }
    }
}
