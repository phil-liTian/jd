
using OuterApi.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Xml.Linq;

namespace OuterApi.Controllers
{
    public class XTDController : BaseApiController
    {
        string QiDianToken = "ITIANDI";
        /// <summary>
        /// 智能客服数据推送
        /// </summary>
        /// <param name="timestamp"></param>
        /// <param name="nonce"></param>
        /// <param name="signature"></param>
        /// <param name="echostr"></param>
        /// <returns></returns>
        [AcceptVerbs("Get", "Post")]
        public async Task<IHttpActionResult> CustomerServicePush(string timestamp, string nonce, string signature="", string echostr="",string encrypt_type="",string msg_signature = "")
        {
            if (string.IsNullOrEmpty(echostr))//表示推送数据
            {
                //接收到xml数据并用XDocument加载
                XDocument XmlParams = XDocument.Load(Request.Content.ReadAsStreamAsync().Result);
               var resulr=await Mc.Custom.Client.APIClient.GetInstance.XTDCustomerServicePush(new Mc.Custom.ClientApp.Service.ContractModel.XTD.CustomerServicePushRequest()
                {
                    Timestamp = timestamp,
                    Nonce = nonce,
                    EncryptType = encrypt_type,
                    MsgSignature = msg_signature,
                    XmlContent = Newtonsoft.Json.JsonConvert.SerializeXNode(XmlParams),
            });
                return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(XmlParams.ToString()) });
            }
            else {//验证有效性
                // 第一步：把字典按Key的字母顺序排序
                string[] Params = { QiDianToken, timestamp, nonce };
                Array.Sort(Params, string.CompareOrdinal);
                string str = string.Join("", Params);
                if (EncryptHelper.HMAC_SHA1(str).ToLower() == signature)
                {
                    return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(echostr) }); ;
                }
            }
             return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("fail") }); 
        }
    }
}
