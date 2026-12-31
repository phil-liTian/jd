using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using YiJia.Tenant.API.Filter;

namespace YiJia.Tenant.API.Controllers
{
    [ConfigAttribute]
    [CheckLogin]
    public class BaseAPIController : ApiController
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// cms后台账户
        /// </summary>
        public CMSUserSModel CMSUser { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public BaseAPIController()
            : base()
        {
        }

        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(Exception ex = null)
        {
            ResponseModel result = new ResponseModel();
            result.Code = 0;
            result.Message = ex != null ? ex.Message : "未知异常";
            return result;
        }

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        public async static System.Threading.Tasks.Task<string> PostAsync(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, System.Text.Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }
    }
}
