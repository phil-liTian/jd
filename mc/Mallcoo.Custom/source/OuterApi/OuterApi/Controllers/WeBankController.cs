using Mc.Custom.ClientApp.Service.ContractModel.OuterAPI;
using Newtonsoft.Json;
using OuterApi.Models;
using OuterApi.Models.JinMao;
using OuterApi.Models.WeBank;
using OuterApi.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace OuterApi.Controllers
{
    public class WeBankController : BaseApiController
    {
        /// <summary>
        /// 生产环境保持一致
        /// </summary>
        //https://svrapi.test.webank.com/m1/api/oauth2/access_token?app_id=W9881642&secret=HhDYuj8zqwFPZqx6RWN0NBRm0BEe2Kz8zwxBgu0psQNhClakLOQsfGlKRKEcw22D&grant_type=client_credential&version=1.0.0
        /// <summary>
        /// 微众开户通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("webank/register/notify")]
        [HttpPost]
        public async Task<WeBankBaseResponse> RegisterNotify([FromUri] RegisterNotifyParamRequest param,[FromBody] RegisterNotifyBodyRequest body)
        {
            // 重置body指针
            (await Request.Content.ReadAsStreamAsync()).Seek(0, System.IO.SeekOrigin.Begin);
            var content = await Request.Content.ReadAsStringAsync();
            var checkResult = param.CheckSign(WeBankAPIClient.TICKET, content);
            if (!checkResult)
            {
                return new WeBankBaseResponse
                {
                    WCode = "13190001",
                    Message = "签名校验失败"
                };
            }
            if(body.actType=="3"||  body.actType == "5")
            {
                var result = await Mc.Custom.Client.APIClient.GetInstance.WeBankRegisterNotifyPublish(new Mc.Custom.ClientApp.Service.ContractModel.WeBank.RegisterNotifyRequest
                {
                    UserId = body.userId
                });
                if (result.Code == 1)
                {
                    return new WeBankBaseResponse
                    {
                        WCode = "0",
                        Message = ""
                    };
                }
                return new WeBankBaseResponse
                {
                    WCode = "13190002",
                    Message = result.Message
                };
            }
            return new WeBankBaseResponse
            {
                WCode = "0",
                Message = ""
            };
        }


        /// <summary>
        /// 同步用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("webank/register/syncuser")]
        [HttpPost]
        public async Task<SyncUserReponse> SyncUser([FromBody] WeBankSyncUserRequest request)
        {
            return await WeBankAPIClient.SyncAccount(request);
        }
    }
}