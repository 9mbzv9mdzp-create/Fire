using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Text.Information
{
    public static class WebService
    {
        /// <summary>
        /// 获取本地的IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetIP()
        {
            string AddressIP = string.Empty;
            foreach (IPAddress _IPAddress in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (_IPAddress.AddressFamily.ToString() == "InterNetwork")
                {
                    AddressIP = _IPAddress.ToString();
                }
            }
            return AddressIP;
        }

        /// <summary>
        /// 获取IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetIP(IHttpContextAccessor _httpContextAccessor)
        {
            //获取ip地址
            string ipaddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            return ipaddress;
        }

        /// <summary>
        /// 获取IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetIP(AuthorizationFilterContext _httpContextAccessor)
        {
            //获取ip地址
            string ipaddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            return ipaddress;
        }

        [DllImport("Iphlpapi.dll")]
        private static extern int SendARP(Int32 dest, Int32 host, ref Int64 mac, ref Int32 length);
        [DllImport("Ws2_32.dll")]
        private static extern Int32 inet_addr(string ip);

        /// <summary>
        /// 获取电脑MACIP地址
        /// </summary>
        /// <returns></returns>
        public static string GetMACIp(IHttpContextAccessor _httpContextAccessor)
        {
            try
            {
                string mac_dest = string.Empty;
                // 在此处放置用户代码以初始化页面

                string strClientIP = _httpContextAccessor.HttpContext.Request.Host.Value.Trim();
                Int32 ldest = inet_addr(strClientIP); //目的地的ip 
                Int32 lhost = inet_addr("");   //本地服务器的ip 
                Int64 macinfo = new Int64();
                Int32 len = 6;
                int res = SendARP(ldest, 0, ref macinfo, ref len);
                string mac_src = macinfo.ToString("X");
                while (mac_src.Length < 12)
                {
                    mac_src = mac_src.Insert(0, "0");
                }
                for (int i = 0; i < 11; i++)
                {
                    if (0 == (i % 2))
                    {
                        if (i == 10)
                        {
                            mac_dest = mac_dest.Insert(0, mac_src.Substring(i, 2));
                        }
                        else
                        {
                            mac_dest = "-" + mac_dest.Insert(0, mac_src.Substring(i, 2));
                        }

                    }
                }
                return mac_dest;
            }
            catch (Exception ex)
            {
                return "";
            }
            
        }
    }
}
