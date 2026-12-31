using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.UnionPay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class UnionPayController : BaseApiController
    {
        /// <summary>
        /// 获取银联支付即会员配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPayMemberConfigResponse> GetPayMemberConfig(GetPayMemberConfigRequest request)
        {
            return await UnionPayService.GetPayMemberConfig(request);
        }

        public async Task<ResponseModel> AddPayMemberInfo(AddPayMemberInfoRequest request)
        {
            await UnionPayService.AddPayMemberInfo(request);
            return new ResponseModel()
            {
                Code = 1
            };
        }


        public async Task<IHttpActionResult> PayMember(PayMemberRequest request)
        {
            //if (request.MsgBody.UserMobile == "13120788136")
            //{
            //    var res = new
            //    {
            //        MsgBody = new
            //        {
            //            RetCode = "0000",
            //            //MbrCardNo = ""
            //        },
            //        MsgMac = new
            //        {
            //            Signature = "b7dab787d19c0ab3f487216d35cb58f0a4ff55b9b9995c1ef48edc6b7092b8bc"
            //        }
            //    };
            //    return Json(res);
            //    return Json("{\"MsgBody\":{\"RetCode\": \"0000\",\"MbrCardNo\": null},\"MsgMac\":{\"Signature\": \"b7dab787d19c0ab3f487216d35cb58f0a4ff55b9b9995c1ef48edc6b7092b8bc\"}}");
            //}
            //return Json("");


            return Json(await UnionPayService.PayMember(request));
        }

        //[HttpPost]
        public void Test(dynamic request)
        {

        }
    }
}
