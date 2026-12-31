
using Mc.ClientUser.Util;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 微信
    /// </summary>
    public class OpenServiceBusiness
    {
        public static string urlOpenServiceBase = System.Configuration.ConfigurationManager.AppSettings["Domain_OpenService"];

        /// <summary>
        /// 发送微信模板消息
        /// </summary>
        /// <param name="templateID"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public ResponseModel<int> SendTemplateMessage(string templateID, long mid, long uid, string data)
        {
            string url = urlOpenServiceBase + "wx/Message/SendTemplateMessage";
            string paras = "";

            var res = Common.GetReponseByURL(url, paras);
            if (!string.IsNullOrEmpty(res))
            {
                ResponseModel<int> model = JsonConvert.DeserializeObject<ResponseModel<int>>(res);
                return model;
            }
            else
            {
                return new ResponseModel<int>() { Code = 0, Message = "接口异常" };
            }
        }

        /// <summary>
        /// 获取微信的AccessToken
        /// </summary>
        /// <param name="appID"></param>
        /// <param name="appSecret"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        public ResponseModel<string,int> GetAccessToken(string appID, string appSecret, long mid)
        {
            string url = urlOpenServiceBase + "wx/GetAccessToken";
            string paras = "";
            var res = Common.GetReponseByURL(url, paras);
            if (!string.IsNullOrEmpty(res))
            {
                return new ResponseModel<string,int>() { Code = 1, Data = res };
            }
            else
            {
                return new ResponseModel<string,int>() { Code = 0, Message = "接口异常" };
            }
        }
    }
}
