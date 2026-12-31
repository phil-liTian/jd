using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.InvoiceCenter.MP.WebSite
{
    public class CommonBLL
    {
        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string UploadBasePath = System.Configuration.ConfigurationManager.AppSettings["UploadBasePath"];
        //public static readonly string OssUrl = System.Configuration.ConfigurationManager.AppSettings["OssUrl"];
        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 当前是否为生产环境。false为测试环境，true为生产环境
        /// </summary>
        public static string IsPublished = System.Configuration.ConfigurationManager.AppSettings["IsPublished"];

        /// <summary>
        /// 当前站点
        /// </summary>
        public static int CurrentSiteID = 31;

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
                case -1:
                    css = "label-warning";
                    break;
            }

            return css;
        }

        public static string GetWEStatusCss(int status)
        {
            string css = "";

            switch (status)
            {
                case 0:
                    css = "label-primary";
                    break;
                case 1:
                    css = "label-info";
                    break;
                case 2:
                    css = "label-success";
                    break;
                case -2:
                    css = "label-danger";
                    break;
                default:
                    css = "label-default";
                    break;
            }

            return css;
        }

        public static string GetInvocieStatusCss(int status)
        {
            string css = "";

            switch (status)
            {
                case 1:
                    css = "label-primary";
                    break;
                case 2:
                    css = "label-info";
                    break;
                case 3:
                    css = "label-success";
                    break;
                case -1:
                    css = "label-warning";
                    break;
                case -2:
                    css = "label-warning";
                    break;
                default:
                    css = "label-danger";
                    break;
            }

            return css;
        }


        public static string SpecialConfig(long mallid,string key)
        {
            var sc_cnf = "";
            var config = Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfig(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = mallid,
                ConfigKey = key
            });
            if(config.Code == 1 && config.Data != null)
            {
                sc_cnf = config.Data.ConfigValue ?? "";
            }
            return sc_cnf;
        }
    }
}