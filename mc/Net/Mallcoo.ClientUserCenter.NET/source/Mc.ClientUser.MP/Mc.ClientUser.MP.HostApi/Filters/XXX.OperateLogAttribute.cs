//using Mc.ClientUser.MP.WebSite.Models;
//using Microsoft.AspNetCore.Http.Extensions;
//using Microsoft.AspNetCore.Mvc.Filters;
//using System.Text;
//using System.Web;
//using ConfigurationManager = System.Configuration.ConfigurationManager;

//namespace Mc.ClientUser.MP.WebSite.Filters
//{
//    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
//    public class OperateLogAttribute : ActionFilterAttribute
//    {
//        private static readonly string hostName = ConfigurationManager.AppSettings["RabbitMQHostName"];
//        private static string password = "1234qwer";
//        /// <summary>
//        /// 是否记录
//        /// </summary>
//        public bool Flag;

//        /// <summary>
//        /// 系统ID
//        /// </summary>
//        public int SystemID;

//        /// <summary>
//        /// 系统名称
//        /// </summary>
//        public string SystemName;

//        /// <summary>
//        /// 构造函数
//        /// </summary>
//        /// <param name="SystemID">系统ID(FilterAPISystemType枚举值)</param>
//        /// <param name="flag">是否记录,true|记录, false|不记录</param>
//        public OperateLogAttribute(int SystemID = 3000010, bool flag = true)
//        {
//            this.Flag = flag;
//            this.SystemID = SystemID;
//            this.SystemName = "PoxBox";
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="filterContext"></param>
//        public override void OnResultExecuted(ResultExecutedContext filterContext)
//        {
//            if (!this.Flag)
//            {
//                return;
//            }
//            PosBoxInterfaceCall interfaceCall = new PosBoxInterfaceCall();
//            interfaceCall.SystemID = (int)this.SystemID;
//            interfaceCall.SystemName = this.SystemName;

//            interfaceCall.HttpMethod = filterContext.HttpContext.Request.Method;
//            interfaceCall.InterfaceUrl = filterContext.HttpContext.Request.GetEncodedUrl();

//            //var formre = filterContext.Request.Content.ReadAsFormDataAsync().Result;
//            //if (formre != null)
//            //{
//            //    interfaceCall.InterfaceForm = HttpUtility.UrlDecode(formre.ToString());
//            //}

//            string queryStr = "";
//            filterContext.HttpContext.Request.Query.ToList().ForEach(t =>
//            {
//                queryStr += t.Key + "=" + t.Value + "&";
//            });

//            interfaceCall.InterfaceQueryString = HttpUtility.UrlDecode(queryStr.ToString());


//            var controllerName = filterContext.RouteData?.Values?["controller"]?.ToString() ?? string.Empty;
//            var actionName = filterContext.RouteData?.Values?["action"]?.ToString() ?? string.Empty;

//            interfaceCall.InterfaceType = string.Format("{0}_{1}", controllerName, actionName);
//            interfaceCall.Ip = Mc.ClientUser.Util.Common.GetIP();

//            //interfaceCall.Version = filterContext.HttpContext.Request.Browser.Version;
//            //interfaceCall.Platform = filterContext.HttpContext.Request.Browser.Platform.ToString();
//            //interfaceCall.Browser = filterContext.HttpContext.Request.Browser.Browser;
//            //interfaceCall.IsMobileDevice = filterContext.HttpContext.Request.Browser.IsMobileDevice;


//            //interfaceCall.UserAgent = filterContext.HttpContext.Request.UserAgent;
//            if (filterContext.Exception != null)
//            {
//                interfaceCall.IsException = true;
//                interfaceCall.InterfaceReturn = filterContext.Exception.ToString();
//            }
//            else
//            {
//                interfaceCall.InterfaceReturn = ReadContentFromBody(filterContext.HttpContext.Response);
//                interfaceCall.IsSuccess = true;
//                interfaceCall.InterfaceReturnCode = filterContext.HttpContext.Response.StatusCode;
//                //interfaceCall.IsSuccess = true;
//            }

//            //RMSInterfaceCallBLL.Add(rms);

//            RabbitMQClientHelper.GetInstance(hostName:hostName, userName:"", password:password).EnqueueAysnc<PosBoxInterfaceCall>("SP_PosBox", interfaceCall);
//        }

//        /// <summary>
//        /// 获取请求参数
//        /// </summary>
//        /// <param name="response"></param>
//        /// <returns></returns>
//        private string ReadContentFromBody(Microsoft.AspNetCore.Http.HttpResponse response)
//        {
//            try
//            {
//                if (response.Body.CanSeek)
//                {
//                    response.Body.Position = 0;
//                    using var stream = new MemoryStream();
//                    response.Body.CopyToAsync(stream).Wait();
//                    stream.Position = 0;
//                    using var reader = new StreamReader(stream, Encoding.UTF8);
//                    var body = reader.ReadToEnd();
//                    response.Body.Position = 0;
//                    return body ?? string.Empty;
//                }
//                return string.Empty;

//            }
//            catch (Exception ex)
//            {
//                return string.Empty;
//            }
//        }

//    }
//}
