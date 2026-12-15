using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure.CustomException
{
    public class CustomException : Exception
    {
        public int code { get; set; }
        public string msg { get; set; }
        public string logMsg { get; set; }

        public CustomException(string msg) : base(msg)
        {
        }
        public CustomException(int code, string msg) : base(msg)
        {
            this.code = code;
            this.msg = msg;
        }

        public CustomException(ResultCode resultCode, string msg) : base(msg)
        {
            this.code = (int)resultCode;
        }

        /// <summary>
        /// 自定义异常
        /// </summary>
        /// <param name="resultCode"></param>
        /// <param name="msg"></param>
        /// <param name="errorMsg">用于记录详细日志到输出介质</param>
        public CustomException(ResultCode resultCode, string msg, object errorMsg) : base(msg)
        {
            this.code = (int)resultCode;
            this.logMsg = errorMsg.ToString();
        }
    }
}
