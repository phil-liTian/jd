using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Gift.MP.WebSite.Util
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

        public static string PayCenter_MP= System.Configuration.ConfigurationManager.AppSettings["PayCenter_MP"];

        /// <summary>
        /// 开启混合支付的商场
        /// </summary>
        public static bool IsMixedPayMall(long mallID) {
            return true;
            //try
            //{
            //    var configSpec = Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfig(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            //    {
            //        MallID = mallID,
            //        ConfigKey = "IsMixedPayMall"
            //    });
            //    if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
            //    {
            //        return configSpec.Data.ConfigValue == "1";
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Mc.Util.LocalLog.GetInstance.LogError("IsMixedPayMall异常", ex);
            //    Mc.Util.LocalLog.GetInstance.LogInfo(ex.ToString());
            //}
            //return false;
        }

        /// <summary>
        /// 当前站点
        /// </summary>
        public static int CurrentSiteID = 15;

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
                case -3:
                case -4:
                    css = "label-danger";
                    break;
                case 2:// 礼品退还成功
                    css = "label-info";
                    break;
                default:// 礼品退还失败
                    css = "label-default";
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

        public static string GetOtherStatusCss(int status)
        {
            string css = "";

            switch (status)
            {
                case 0:
                    css = "label-default";
                    break;
                case 1:
                    css = "label-success";
                    break;
                case 2:// 礼品退还成功
                    css = "label-danger";
                    break;
                case 3:
                case 4:
                case 5:
                case 6:
                    css = "label-warning";
                    break;
                default:// 礼品退还失败
                    css = "label-default";
                    break;

            }

            return css;
        }

        public static string GetPayStatusCss(int status)
        {
            string css = "";

            switch (status)
            {
                case 1:
                    css = "label-default";
                    break;
                case 2:
                    css = "label-success";
                    break;
               
                case 3:// 礼品退还成功
                    css = "label-danger";
                    break;
                case -2:
                case 5:
                    css = "label-warning";
                    break;
                default:// 礼品退还失败
                    css = "label-default";
                    break;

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
        /// 获取资格优惠核心核销状态
        /// </summary>
        /// <returns></returns>
        public static string GetDiscountCoreDeductStatusCss(DiscountCoreDeductStatus status) {

            string css = "label-default";
            switch (status)
            {
                case DiscountCoreDeductStatus.Un:
                    break;
                case DiscountCoreDeductStatus.UnDeduct:
                    break;
                case DiscountCoreDeductStatus.Deducted:
                    css = "label-success";
                    break;
                case DiscountCoreDeductStatus.Return:
                    css = "label-danger";
                    break;
                case DiscountCoreDeductStatus.DeductFail:
                    break;
                case DiscountCoreDeductStatus.ReturnFail:
                    break;
                case DiscountCoreDeductStatus.DeductTimeout:
                    css = "label-warning";
                    break;
                case DiscountCoreDeductStatus.ReturnTimeout:
                    css = "label-warning";
                    break;
                default:
                    css = "label-default";
                    break;
            }
            return css;
        }
        /// <summary>
        /// 获取金额优惠核心核销状态
        /// </summary>
        /// <returns></returns>
        public static string GetDiscountDeductStatusCss(DiscountDeductStatus status)
        {

            string css = "label-default";
            switch (status)
            {
                case DiscountDeductStatus.Un:
                    break;
                case DiscountDeductStatus.UnDeduct:
                    break;
                case DiscountDeductStatus.Deducted:
                    css = "label-success";
                    break;
                case DiscountDeductStatus.Return:
                    css = "label-danger";
                    break;
                case DiscountDeductStatus.DeductFail:
                    break;
                case DiscountDeductStatus.ReturnFail:
                    break;
                case DiscountDeductStatus.DeductTimeout:
                    css = "label-warning";
                    break;
                case DiscountDeductStatus.ReturnTimeout:
                    css = "label-warning";
                    break;
                default:
                    css = "label-default";
                    break;
            }
            return css;
        }

        /// <summary>
        /// 根据状态值得到样式【-1、0、1】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetRefundStatusCss(RefundOrderStatus status)
        {
            string css = "";
            switch (status)
            {
                case RefundOrderStatus.None:
                    
                case RefundOrderStatus.Auditing:
                    css = "label-warning";
                    break;
                case RefundOrderStatus.UserCancel:
 
                case RefundOrderStatus.AuditReject:
  
                case RefundOrderStatus.AuditSuccess:
                    css = "label-danger";
                    break;
                case RefundOrderStatus.WaitRefund:
                    css = "label-info";
                    break;
                case RefundOrderStatus.Refunded:
                    css = "label-success";
                    break;
                case RefundOrderStatus.RefundFailed:
                    css = "label-default";
                    break;
                default:
                    break;
            }
            return css;
        }
    }
}