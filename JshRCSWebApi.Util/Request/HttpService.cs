using JshRCSWebApi.Util.Log;
using Newtonsoft.Json;
using System.Collections.Specialized;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace JshWMSWeb.Util.Request
{
    /// <summary>
    /// http连接基础类，负责底层的http通信
    /// </summary>
    public class HttpService
    {

        public static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
        {
            //直接确认，否则打不开    
            return true;
        }

        public static string Post(string xml, string url, bool isUseCert, int timeout)
        {
            System.GC.Collect();//垃圾回收，回收没有正常关闭的http连接

            string result = "";//返回结果

            HttpWebRequest request = null;
            HttpWebResponse response = null;
            Stream reqStream = null;

            try
            {
                //设置最大连接数
                ServicePointManager.DefaultConnectionLimit = 200;
                //设置https验证方式
                if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
                {
                    ServicePointManager.ServerCertificateValidationCallback =
                            new RemoteCertificateValidationCallback(CheckValidationResult);
                }

                /***************************************************************
                * 下面设置HttpWebRequest的相关属性
                * ************************************************************/
                request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "POST";
                request.Timeout = timeout * 1000;

                //设置代理服务器
                //WebProxy proxy = new WebProxy();                          //定义一个网关对象
                //proxy.Address = new Uri(WxPayConfig.PROXY_URL);              //网关服务器端口:端口
                //request.Proxy = proxy;

                //设置POST的数据类型和长度
                request.ContentType = "text/xml";
                byte[] data = System.Text.Encoding.UTF8.GetBytes(xml);
                request.ContentLength = data.Length;

                //是否使用证书
                if (isUseCert)
                {
                    //string path = HttpContext.Current.Server.MapPath("//");//根目录 HttpContext.Current.Request.PhysicalApplicationPath;
                    //Log.Debug("WxPayApi", "PostXml used cert" + path + WxPayConfig.SSLCERT_PATH+"-"+ WxPayConfig.SSLCERT_PASSWORD);
                    //X509Certificate2 cert = new X509Certificate2(path + WxPayConfig.SSLCERT_PATH, WxPayConfig.SSLCERT_PASSWORD);
                    //request.ClientCertificates.Add(cert);
                    
                }

                //往服务器写入数据
                reqStream = request.GetRequestStream();
                reqStream.Write(data, 0, data.Length);
                reqStream.Close();

                //获取服务端返回
                response = (HttpWebResponse)request.GetResponse();

                //获取服务端返回数据
                StreamReader sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                result = sr.ReadToEnd().Trim();
                sr.Close();
            }
            catch (System.Threading.ThreadAbortException e)
            {
                LogError.WriteTextLog("HttpService", "Thread - caught ThreadAbortException - resetting.");
                LogError.WriteTextLog("Exception message: {0}", e.Message);
                System.Threading.Thread.ResetAbort();
            }
            catch (WebException e)
            {
                LogError.WriteTextLog("HttpService", e.ToString());
                if (e.Status == WebExceptionStatus.ProtocolError)
                {
                    LogError.WriteTextLog("HttpService", "StatusCode : " + ((HttpWebResponse)e.Response).StatusCode);
                    LogError.WriteTextLog("HttpService", "StatusDescription : " + ((HttpWebResponse)e.Response).StatusDescription);
                }
                throw new Exception(e.ToString());
            }
            catch (Exception e)
            {
                LogError.WriteTextLog("HttpService", e.ToString());
                throw new Exception(e.ToString());
            }
            finally
            {
                //关闭连接和流
                if (response != null)
                {
                    response.Close();
                }
                if(request != null)
                {
                    request.Abort();
                }
            }
            return result;
        }

        /// <summary>
        /// Post请求，用于Git
        /// </summary>
        /// <param name="url"></param>
        /// <param name="paramString"></param>
        /// <returns></returns>
        public static string Post(string url, Dictionary<string, object> APIParameter)
        {
            //StringBuilder dlives_datastr = new StringBuilder("{");
            //foreach (string item in APIParameter.Keys)
            //{
            //    dlives_datastr.Append(string.Format("\"" + item + "\":\"" + APIParameter[item] + "\","));
            //}
            //dlives_datastr.Remove(dlives_datastr.ToString().Length - 1, 1);
            //dlives_datastr.Append("}");
            string paramString = JsonConvert.SerializeObject(APIParameter);

            string result = "";
            //HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            HttpWebRequest request = null;
            //如果是发送HTTPS请求 
            if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
            {
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);
                //关于ServicePointManager.SecurityProtocol的设置是解决问题的关键。
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Ssl3;
                //.Net4.0
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                //.Net4.5
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                request = WebRequest.Create(url) as HttpWebRequest;
                request.ProtocolVersion = HttpVersion.Version10;
            }
            else
            {
                request = WebRequest.Create(url) as HttpWebRequest;
            }
            //request.Timeout = 5000;
            request.Proxy = null;
            request.Timeout = Timeout.Infinite;
            request.KeepAlive = true;
            request.Method = "POST";
            request.ContentType = "application/json";
            #region 添加Post 参数

            byte[] data = Encoding.UTF8.GetBytes(paramString);
            request.ContentLength = data.Length;
            using (Stream reqStream = request.GetRequestStream())
            {
                reqStream.Write(data, 0, data.Length);
                reqStream.Close();
            }
            #endregion

            HttpWebResponse resp = (HttpWebResponse)request.GetResponse();
            Stream stream = resp.GetResponseStream(); 
            //获取响应内容
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8)) 
            {
                result = reader.ReadToEnd();
            }
            return result;                      
        }

        /// <summary>
        /// 处理http GET请求，返回数据
        /// </summary>
        /// <param name="url">请求的url地址</param> 
        /// <returns>http GET成功后返回的数据，失败抛WebException异常</returns>
        public static string Get(string url)
        {
            System.GC.Collect();
            string result = "";

            HttpWebRequest request = null;
            HttpWebResponse response = null;

            //请求url以获取数据
            try
            {
                //设置最大连接数
                ServicePointManager.DefaultConnectionLimit = 200;
                //设置https验证方式
                if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
                {
                    ServicePointManager.ServerCertificateValidationCallback =
                            new RemoteCertificateValidationCallback(CheckValidationResult);
                }

                /***************************************************************
                * 下面设置HttpWebRequest的相关属性
                * ************************************************************/
                request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "GET";

                //设置代理
                //WebProxy proxy = new WebProxy();
                //proxy.Address = new Uri(WxPayConfig.PROXY_URL);
                //request.Proxy = proxy;

                //获取服务器返回
                response = (HttpWebResponse)request.GetResponse();

                //获取HTTP返回数据
                StreamReader sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                result = sr.ReadToEnd().Trim();
                sr.Close();
            }
            catch (System.Threading.ThreadAbortException e)
            {
                LogError.WriteTextLog("HttpService","Thread - caught ThreadAbortException - resetting.");
                LogError.WriteTextLog("Exception message: {0}", e.Message);
                System.Threading.Thread.ResetAbort();
            }
            catch (WebException e)
            {
                LogError.WriteTextLog("HttpService", e.ToString());
                if (e.Status == WebExceptionStatus.ProtocolError)
                {
                    LogError.WriteTextLog("HttpService", "StatusCode : " + ((HttpWebResponse)e.Response).StatusCode);
                    LogError.WriteTextLog("HttpService", "StatusDescription : " + ((HttpWebResponse)e.Response).StatusDescription);
                }
                throw new Exception(e.ToString());
            }
            catch (Exception e)
            {
                LogError.WriteTextLog("HttpService", e.ToString());
                throw new Exception(e.ToString());
            }
            finally
            {
                //关闭连接和流
                if (response != null)
                {
                    response.Close();
                }
                if (request != null)
                {
                    request.Abort();
                }
            }
            return result;
        }

        /// <summary>
        /// Get请求
        /// </summary>
        /// <param name="ApiUrl"></param>
        /// <param name="ValueList"></param>
        /// <returns></returns>
        public static string Get(string ApiUrl, Dictionary<string, object> ValueList)
        {
            string tail = ApiUrl.Substring(ApiUrl.Length - 1, 1);
            ApiUrl = tail == "?" ? ApiUrl : ApiUrl + "?";
            StringBuilder sbstr = new StringBuilder(ApiUrl);

            foreach (string item in ValueList.Keys)//拼接
            {
                sbstr.Append(item + "=" + ValueList[item] + "&");
            }
            sbstr.Remove(sbstr.Length - 1, 1);

            WebClient WebClientObj = new WebClient();
            WebClientObj.Encoding = Encoding.UTF8;//定义对象语言
            return WebClientObj.DownloadString(sbstr.ToString());
        }
    }
}