using JshRCSWebApi.Util.FileHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Text;

namespace JshRCSWebApi.Util.FileHelper
{
    public class SysConfig
    {
        /// <summary>
        /// 系统配置Json文件路径
        /// </summary>
        private static readonly string ConfigPath = FileHelpers.GetAbsolutePath("appsettings.json");
        
        private static readonly string WebApiConfigPath = FileHelpers.GetAbsolutePath("WcsWebApiConfig.json");

        #region 数据库配置

        /// <summary>
        /// 属性集合 使用:Params.属性名称
        /// </summary> 
        public static dynamic Params { get; set; }

        /// <summary>
        /// 接口参数
        /// </summary>
        public static dynamic WebApiParams { get;set; }
        #endregion


        public static void SaveConfig()
        {
            try
            {
                // 将动态对象转换为JObject以便序列化
                JObject configObject = JObject.FromObject(Params); 

                string json = JsonConvert.SerializeObject(Params, Formatting.Indented);
                File.WriteAllText(ConfigPath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                throw new Exception("保存配置文件失败", ex);
            }
        }


        #region 初始化系统配置 
        /// <summary>
        /// 初始化配置
        /// </summary> 
        public static void InitConfig()
        {
            try
            {
                if (!System.IO.File.Exists(ConfigPath))
                {
                    return;
                }

                try
                {
                    using (FileStream fs = new FileStream(ConfigPath, FileMode.Open, FileAccess.Read))
                    {
                        StreamReader file = new StreamReader(fs, Encoding.Default);
                        using (JsonTextReader reader = new JsonTextReader(file))
                        {
                            Params = JToken.ReadFrom(reader);
                        }
                    }

                    if (System.IO.File.Exists(WebApiConfigPath))
                    {
                        using (FileStream fs = new FileStream(WebApiConfigPath, FileMode.Open, FileAccess.Read))
                        {
                            StreamReader file = new StreamReader(fs, Encoding.Default);
                            using (JsonTextReader reader = new JsonTextReader(file))
                            {
                                WebApiParams = JToken.ReadFrom(reader);
                            }
                        }
                    }
                    
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
        #endregion
    }
}
