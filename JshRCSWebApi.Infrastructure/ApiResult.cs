using JshRCSWebApi.Infrastructure.Constants;
using JshRCSWebApi.Infrastructure.CustomException;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure
{
    public class ApiResult
    {
        public int code { get; set; }
        public string msg { get; set; }
        /// <summary>
        /// 如果data值为null，则忽略序列化将不会返回data字段
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public object data { get; set; }

        /// <summary>
        /// 初始化一个新创建的APIResult对象，使其表示一个空消息
        /// </summary>
        public ApiResult()
        {
        }

        /// <summary>
        /// 初始化一个新创建的 ApiResult 对象
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        public ApiResult(int code, string msg)
        {
            this.code = code;
            this.msg = msg;
        }
       
        /// <summary>
        /// 初始化一个新创建的 ApiResult 对象
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        public ApiResult(int code, string msg, object data)
        {
            this.code = code;
            this.msg = msg;
            if (data != null)
            {
                this.data = data;
            }
        }

        /// <summary>
        /// 返回成功消息
        /// </summary>
        /// <returns></returns>
        public ApiResult Success()
        {
            this.code = (int)ResultCode.SUCCESS;
            this.msg = "success";
            return this;
        }

        ///// <summary>
        ///// 返回成功消息
        ///// </summary>
        ///// <param name = "data" > 数据对象 </ param >
        ///// < returns > 成功消息 </ returns >
        //public static ApiResult Success(object data) { return new ApiResult(HttpStatus.SUCCESS, "success", data); }

        /// <summary>
        /// 返回成功消息
        /// </summary>
        /// <param name="msg">返回内容</param>
        /// <returns>成功消息</returns>
        public static ApiResult Success(string msg = "success") { return new ApiResult(HttpStatus.SUCCESS, msg, null); }

        /// <summary>
        /// 返回成功消息
        /// </summary>
        /// <param name="msg">返回内容</param>
        /// <param name="data">数据对象</param>
        /// <returns>成功消息</returns>
        public static ApiResult Success(string msg = "", object data = null) { return new ApiResult(HttpStatus.SUCCESS, msg, data); }

        /// <summary>
        /// 访问被拒
        /// </summary>
        /// <returns></returns>
        public ApiResult On401()
        {
            this.code = (int)ResultCode.DENY;
            this.msg = "access denyed";
            return this;
        }
        public ApiResult Error(ResultCode resultCode, string msg = "")
        {
            this.code = (int)resultCode;
            this.msg = msg;
            return this;
        }

        /// <summary>
        /// 返回失败消息
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ApiResult Error(int code, string msg) { return new ApiResult(code, msg); }
       
   

        /// <summary>
        /// 返回失败消息
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ApiResult Error(string msg) { return new ApiResult((int)ResultCode.CUSTOM_ERROR, msg); }

        public override string ToString()
        {
            return $"msg={msg},data={data}";
        }
    }

    public class ApiResult<T> : ApiResult
    {
        public T Result { get; set; }
        public override string ToString()
        {
            return $"{base.ToString()}\r{Result?.ToString()}";
        }
    }
}
