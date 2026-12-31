using OuterApi.Models.XC;
using OuterApi.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using OuterApi.Models;

namespace OuterApi.Controllers
{
    public class XCController : BaseOuterAPIController
    {
        internal override string GetAppSecret(string appId)
        {
            //临时配置
            switch (appId)
            {
                case "xcb1d33c0ad5783471":
                    return "4f4ecf4674df69035c69958431087bdf";
            }

            #region 测试环境
            //测试环境
            if (Util.Config.EnvironmentType == "0")
            {
                switch (appId)
                {
                    case "testcbf14ea5d48b0f88":
                        return "9ca6f22c962187754fe79f93a4d770c7";
                }
            }
            #endregion

            return "";
        }
        /// <summary>
        /// 新城集团联名登录-生成ticket
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [OuterAPISignAuth]
        public async Task<GetMPSinglePointTicketResponse> GetMPSinglePointTicket(GetMPSinglePointTicketRequest request)
        {
            var result = new GetMPSinglePointTicketResponse();
//#if DEBUG
//            result.Ticket = "c56c2f69bccc435a9fd5d5eec54b31668ea4b656d1aa48a6a8800412e908ca2a";
//            return result;
//#endif
            var res = await Mc.Custom.Client.APIClient.GetInstance.XCGetMPSinglePointTicket(new Mc.Custom.ClientApp.Service.ContractModel.XC.GetMPSinglePointTicketRequest()
            {
                AccountID = request.AccountID,
                Expires = request.Expires,
            });
            if (res.Code != 1)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                result.Ticket = "";
            }
            else
            {
                result.Ticket = res.Data;
            }
            return result;
        }
    }
}