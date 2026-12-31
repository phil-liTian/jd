using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Enum;
using System.Net;

namespace Mc.Park.MP.WebSite.Util
{
    public class CommonBLL
    {
        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string UploadBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UploadBasePath"];
        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 当前是否为生产环境。false为测试环境，true为生产环境 by吴乐富@2014-03-11
        /// </summary>
        public static string IsPublished =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["IsPublished"];
    
        /// <summary>
        /// 当前站点
        /// </summary>
        public static int CurrentSiteID = 7;

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static void GotoError(int? id = 1, string msg = "", string mid = "", string groupid = "")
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
            string urlSuffix = (string.IsNullOrEmpty(mid) ? "/home/error?msg={0}" : "/home/error?msg={0}&mallID=" + mid + "&groupID=" + groupid);
            var httpContext = RepositoryContainer.Resolve<IHttpContextAccessor>().HttpContext;
            httpContext.Response.Redirect(string.Format(urlSuffix, WebUtility.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)), true);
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
        #region 取特定字段的值，设定特定字段的值 利用反射实现
        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 设置类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="Value"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool SetModelValue(string FieldName, string Value, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object v = Convert.ChangeType(Value, Ts.GetProperty(FieldName).PropertyType);
                Ts.GetProperty(FieldName).SetValue(obj, v, null);
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        /// <summary>
        /// 发票类型
        /// </summary>
        /// <returns></returns>

        public static Dictionary<int,string> GetInvoiceType()
        {
            Dictionary<int, string> dic = new Dictionary<int, string>();
            foreach (InvoiceType item in System.Enum.GetValues(typeof(InvoiceType)))
            {
                dic.Add(item.GetValue(), item.GetDesc());
            }
            return dic;
        }

        /// <summary>
        /// parkid校验，文案描述
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetErrorParkText()
        {
            return "异常：访问异常，请联系管理员！！！！！";
        }

        /// 获取开票描述
        /// </summary>
        /// <param name="invoiceStatesType"></param>
        /// <returns></returns>
        public static string GetInviceDesc(Enum.InvoiceStatesType invoiceStatesType)
        {
            String ResTxt = "未申请开票";
            switch (invoiceStatesType)
            {
                case InvoiceStatesType.Success:
                    ResTxt = "开票成功";
                    break;
                case InvoiceStatesType.Fail:
                    ResTxt = "开票失败";
                    break;
                case InvoiceStatesType.Opening:
                    ResTxt = "开票中";
                    break;
            }
            return ResTxt;
        }

        public static string GetYDResultText(string code)
        {
            string res = "未知";
            switch (code)
            {
                case "01":
                    res = "成功";
                    break;
                case "02":
                    res = "失败";
                    break;
            }
            return res;
        }

        /// <summary>
        /// mallid校验，文案描述
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetErrorMallIDRoleText()
        {
            return "异常：指定商场无效，请联系管理员！！！！！";
        }
    }
}