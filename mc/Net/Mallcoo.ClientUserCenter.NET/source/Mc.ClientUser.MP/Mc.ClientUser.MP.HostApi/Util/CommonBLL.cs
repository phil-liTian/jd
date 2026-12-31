using Microsoft.AspNetCore.Mvc;
using System.Web;
using HttpContext = System.Web.HttpContext;

namespace Mc.ClientUser.MP.HostApi.Util
{
    public class CommonBLL
    {
        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string UploadBasePath = System.Configuration.ConfigurationManager.AppSettings["UploadBasePath"];
        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];
        /// <summary>
        /// 500异常页面
        /// </summary>
        public static string SiteDomain_MallMp500Error = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_MallMp500Error"];
        /// <summary>
        ///2020-07 大文件上传基础路径
        /// </summary>        
        public static readonly string UploadFileBasePath = System.Configuration.ConfigurationManager.AppSettings["UploadFileBasePath"];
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
                case 2:
                    css = "label-danger";
                    break;
                case -2:
                    css = "label-warning";
                    break;

            }

            return css;
        }

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        [Obsolete("增加Return", error: false)]
        public static RedirectResult GotoError(int? id = 1, string msg = "", string mid = "", string groupid = "")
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
                    default:
                        break;
                }
            }
            string url = "http://" + HttpContext.Current.Request.Url.Host + (string.IsNullOrEmpty(mid) ? "/home/error?msg={0}" : "/home/error?msg={0}&mallID=" + mid + "&groupID=" + groupid);
            return new RedirectResult(string.Format(url, System.Web.HttpUtility.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)));
        }

        /// <summary>
        /// 获取平台用户类型
        /// </summary>
        /// <returns></returns>
        public static string GetMPTypeName(long? mallID, long? shopID)
        {
            string name = string.Empty;
            //商场
            if (mallID.HasValue && mallID > 0)
            {
                name = "商场平台";
            }
            //商户
            else if (shopID.HasValue && shopID > 0)
            {
                name = "商家平台";
            }
            //猫酷
            else
            {
                name = "运营平台";
            }

            return name;
        }

        /// <summary>
        /// 字符串指定位置替换成*
        /// </summary>
        /// <param name="value"></param>
        /// <param name="startLen"></param>
        /// <param name="endLen"></param>
        /// <param name="specialChar"></param>
        /// <returns></returns>
        public static string ReplaceWithSpecialChar(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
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

        /// <summary>
        /// MP500异常页面
        /// </summary>
        /// <returns></returns>
        public static RedirectResult Goto500Error()
        {
            return new RedirectResult(SiteDomain_MallMp500Error);
        }
    }
}
