using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.Invite.MP.WebSite.Util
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
        /// 当前是否为生产环境。false为测试环境，true为生产环境 by吴乐富@2014-03-11
        /// </summary>
        public static string IsPublished = System.Configuration.ConfigurationManager.AppSettings["IsPublished"];
    
        /// <summary>
        /// 当前站点
        /// </summary>
        public static int CurrentSiteID = 54; // invite站点

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static void GotoError(int? id = 1, string msg = "",string url = "")
        {
            if (!string.IsNullOrEmpty(url))
            {
                HttpContext.Current.Response.Redirect(url);
                HttpContext.Current.Response.End();
                return;
            }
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

            HttpContext.Current.Response.Redirect(string.Format("/home/error?msg={0}", HttpContext.Current.Server.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)), true);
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
                default:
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
        /// 根据状态值得到样式【-1...、0、1...】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetOrderStatusExtTxt(int status)
        {
            if (status == 1)
            {
                return "待支付";
            }
            if (status == 2)
            {
                return "已支付";
            }
            if (status == -1|| status == -2)
            {
                return "已取消";
            }
            if (status == 4)
            {
                return "退款成功";
            }
            if (status == 3)
            {
                return "退款中";
            }
            return "";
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
        /// 获取图片地址，
        /// </summary>
        /// <param name="imgUrl"></param>
        /// <returns></returns>
        public static string GetImgUrl(string urlStr) 
        {
            var defaultImg = CommonBLL.DynamicImagePath + WebConfig.img_folder + WebConfig.DefaultSrc;
            if (string.IsNullOrEmpty(urlStr))
            {
                return defaultImg;
            }
            var imgUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(urlStr, 100, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
            return string.IsNullOrEmpty(imgUrl) ? defaultImg : imgUrl;
        }
        /// <summary>
        /// 把枚举转换为键值对集合
        /// </summary>
        /// <param name="enumType">枚举类型</param>
        /// <param name="getText">获得值得文本</param>
        /// <returns>以枚举值为key，枚举文本为value的键值对集合</returns>
        public static Dictionary<int, string> EnumToDictionary(Type enumType)
        {
            if (!enumType.IsEnum)
            {
                throw new ArgumentException("传入的参数必须是枚举类型！", "enumType");
            }
            Dictionary<int, string> enumDic = new Dictionary<int, string>();
            Array enumValues = System.Enum.GetValues(enumType);
            foreach (System.Enum enumValue in enumValues)
            {
                int key = Convert.ToInt32(enumValue);
                string enumName = enumValue.ToString();
                System.Reflection.FieldInfo field = enumType.GetField(enumName);
                System.ComponentModel.DescriptionAttribute attribute = Attribute.GetCustomAttribute(field, typeof(System.ComponentModel.DescriptionAttribute)) as System.ComponentModel.DescriptionAttribute;
                if (attribute != null)
                {
                    enumName = attribute.Description;
                }
                enumDic.Add(key, enumName);
            }
            return enumDic;
        }
    }
}