using Mc.Mall.Enum;
using Mc.Mall.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml;

namespace Mc.Mall.MP.WebSite.Util
{
    public class CommonBLL
    {
        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string UploadBasePath = System.Configuration.ConfigurationManager.AppSettings["UploadBasePath"];

        /// <summary>
        /// 视频播放路径
        /// </summary>        
        public static readonly string VideoFilePath = System.Configuration.ConfigurationManager.AppSettings["VideoFilePath"];
        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 项目版CMS路径
        /// </summary>
        public static string SiteDomain_CMS_XMB = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_CMS_XMB"];

        /// <summary>
        /// 当前站点
        /// </summary>
        public static int CurrentSiteID = 2;


        /// <summary>
        /// 上线多场次活动的商场
        /// </summary>
        public static string ActSessionMallIDList = System.Configuration.ConfigurationManager.AppSettings["ActSessionMallIDList"];

        /// <summary>
        /// 上线V1版本活动的商场
        /// </summary>
        public static string ActvityV1MallIDList = System.Configuration.ConfigurationManager.AppSettings["ActvityV1MallIDList"];


        /// <summary>
        /// 开通VIP插队的商场
        /// </summary>
        public static string VipQueueMallIDList = System.Configuration.ConfigurationManager.AppSettings["VipQueueMallIDList"];

        /// <summary>
        /// Oss
        /// </summary>        
        public static readonly string OssUrl = System.Configuration.ConfigurationManager.AppSettings["OssUrl"];
        public static readonly string Current_SiteDomain_MP = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_MP"];

        /// <summary>
        /// 判断是否使用了活动V2
        /// </summary>
        /// <returns></returns>
        public static bool IsEnableActV2(long mallId)
        {
            bool flag = false;

            if (!string.IsNullOrEmpty(ActSessionMallIDList))
            {
                var idList = ActSessionMallIDList.Split(',').Select<string, long>(t => Convert.ToInt64(t)).ToList();
                if (idList != null && idList.Any())
                {
                    flag = idList.Contains(mallId);
                }
            }

            return flag;
        }

        /// <summary>
        /// 判断是否使用了活动V1
        /// </summary>
        /// <returns></returns>
        public static bool IsEnableActV1(long mallId)
        {
            bool flag = false;

            if (!string.IsNullOrEmpty(ActvityV1MallIDList))
            {
                var idList = ActvityV1MallIDList.Split(',').Select<string, long>(t => Convert.ToInt64(t)).ToList();
                if (idList != null && idList.Any())
                {
                    flag = idList.Contains(mallId);
                }
            }

            return flag;
        }

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static void GotoError(int? id = 1, string msg = "")
        {
            string err = "对不起，该页面无法访问！";
            if (id.HasValue)
            {
                switch (id.Value)
                {
                    case 1:
                        err = "你无权访问该页面！";
                        break;
                    case 2:
                        err = "参数错误！";
                        break;
                    case 3:
                        err = "暂未开通该功能，请联系客服人员开通！";
                        break;
                    case 66:
                        err = "请勿手动修改地址";
                        break;
                    default:
                        break;
                }
            }

            HttpContext.Current.Response.Redirect(string.Format("/home/error?msg={0}", HttpContext.Current.Server.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)), true);
            HttpContext.Current.Response.End();
        }

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static void GotoPlugin(long mallid)
        {
            var pluginsite = ConfigurationManager.AppSettings["Site_Plugin"].Trim();
            if (!string.IsNullOrWhiteSpace(pluginsite))
            {
                pluginsite = pluginsite + "?mallID=" + mallid;
                HttpContext.Current.Response.Redirect(pluginsite);
                HttpContext.Current.Response.End();
            }
        }

        /// <summary>
        /// 跳转到自定义500错误页
        /// </summary>
        /// <param name="msg"></param>
        public static void Goto500Error(string msg = "")
        {
            HttpContext.Current.Response.Redirect("/error.html");
            HttpContext.Current.Response.End();
        }


        /// <summary>
        /// 根据状态值得到样式【-1、0、1】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetStatusCss(int status)
        {
            string css = "";

            switch (status)
            {
                case 0:
                    css = "label-warning";
                    break;
                case 1:
                    css = "label-success";
                    break;
                case -1:
                    css = "label-danger";
                    break;

            }

            return css;
        }

        /// <summary>
        /// 根据状态值得到样式【-1...、0、1...】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetStatusExtCss(int status)
        {
            string css = "";

            if (status == 0)
            {
                css = "label-warning";
            }
            else if (status > 0)
            {
                css = "label-success";
            }
            else
            {
                css = "label-danger";
            }

            return css;
        }

        /// <summary>
        /// 根据同步状态值得到文本
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetSyncStatusText(int status)
        {
            string text = "";

            switch (status)
            {
                case 0:
                    text = "同步中";
                    break;
                case 1:
                    text = "成功";
                    break;
                case -1:
                    text = "失败";
                    break;
            }

            return text;
        }

        /// <summary>
        /// 去除特殊字符
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string RemoveSpecialCharacter(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return str;
            return str.Replace("\n", "").Replace("\r", "").Replace("\\", "").Replace("/", "").Replace(":", "").Replace("*", "").Replace("?", "").Replace("<", "").Replace(">", "").Replace("|", "").Replace("\"", "").Trim();
        }

        /// <summary>
        /// 是否为登记为允许的域名
        /// </summary>
        /// <param name="orgin"></param>
        /// <returns></returns>
        public static bool IsOrginAllowed(string orgin)
        {
            Func<string, List<string>> funcOrgins = (site) =>
            {
                string orginFormatString = "http://{0}.mp{1}.mallcoo.cn";
                List<string> orgins = new List<string>();
                orgins.Add(string.Format(orginFormatString, site, "-t"));//pre
                orgins.Add(string.Format(orginFormatString, site, "-p"));//preprd
                orgins.Add(string.Format(orginFormatString, site, ""));//prd
                return orgins;
            };

            //允许的域（包括本地调试用的域，如content1.mp-t.mallcoo.cn）
            List<string> allowOrgins = new List<string>();
            allowOrgins.AddRange(funcOrgins("content"));
            allowOrgins.Add("http://content1.mp-t.mallcoo.cn");

            return false;
        }

        /// <summary>
        /// 是否为mp后台域名(用于js跨域访问)
        /// </summary>
        /// <param name="origin"></param>
        /// <returns></returns>
        public static bool IsMPOrigin(string origin)
        {
            if (origin == null)
                return false;

            var index = origin.Replace("-t", "").Replace("-p", "").IndexOf("mp.mallcoo.cn");
            return index >= 0;
        }

        /// <summary>
        /// 富文本防止Xss攻击处理
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string AnitXssForRichText(string value)
        {
            if (value == null)
                return value;
            return value.Replace("<script>", HttpUtility.HtmlEncode("<script>")).Replace("</script>", HttpUtility.HtmlEncode("</script>"));

        }

        /// <summary>
        /// 严整特殊字符
        /// </summary>
        public static bool CheckString(string source)
        {
            string[] str = { "~", "!", "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "+", "{", "}", ":", "\"", "<", ">", "?", "！", "￥", "……", "（", "）", "——", "：", "“", "《", "》", "？" };
            for (int i = 0; i < str.Length; i++)
            {
                if (source.IndexOf(str[i]) > -1)
                    return false;
            }
            return true;
        }

        public static bool IsVipQueue(long mallID)
        {
            var vipRes = Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfig(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                ConfigKey = "Catering_VipQueue",
                MallID = mallID
            });
            if (vipRes.Code == 1 && vipRes.Data != null)
            {
                return vipRes.Data.ConfigValue == "1";
            }
            return false;
        }
        /// <summary>
        /// 获取跨域节点
        /// </summary>
        /// <returns></returns>
        public static XmlNodeList GetCrossDomainHosts()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/Host.xml")); //加载xml  
            return xmlDoc.SelectNodes("Hosts/Host"); //xml节点的路径
        }

        /// <summary>
        /// 获取1970到当天的天数
        /// </summary>
        /// <returns></returns>
        public static long GetLongTime()
        {
            return Convert.ToInt64(Math.Floor(DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalDays));
        }
        
        /// <summary>
        /// 字符串指定位置替换成*
        /// </summary>
        /// <param name="value"></param>
        /// <param name="startLen"></param>
        /// <param name="endLen"></param>
        /// <param name="specialChar"></param>
        /// <returns></returns>
        public static string ReplaceWithSpecialChars(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) || !isReplace)
                {
                    return value;
                }
                int lenth = value.Length - startLen - endLen;
                if (lenth <= 0)
                {
                    return value;
                }
                string replaceStr = value.Substring(startLen, lenth);
                string specialStr = string.Empty;
                for (int i = 0; i < replaceStr.Length; i++)
                {
                    specialStr += specialChar;
                }
                value = value.Substring(0, startLen) + specialStr + value.Substring(startLen + lenth, endLen);
            }
            catch (Exception)
            {
                throw;
            }
            return value;
        }
    }
}


















