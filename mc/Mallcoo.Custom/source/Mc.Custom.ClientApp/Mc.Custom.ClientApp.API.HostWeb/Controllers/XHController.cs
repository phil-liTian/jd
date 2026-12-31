using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.XH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class XHController : BaseApiController
    {
        [HttpPost]
        public async Task<GetVipSalesTotalBonusResponse> GetVipSalesTotalBonus(GetVipSalesTotalBonusRequest request)
        {
            return await XHService.GetVipSalesTotalBonus(request);
        }

        [HttpPost]
        public async Task<GetUserInfoResponse> GetUserInfo(GetUserInfoRequest request)
        {
            return await XHService.GetUserInfo(request);
        }

        /// <summary>
        /// 支付订单信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetPayOrderInfoResponse> GetPayOrderInfo(GetPayOrderInfoRequest request)
        {
            request.UserID = UID;
            return await XHService.GetPayOrderInfo(request);
        }

        /// <summary>
        /// 用户是否设置密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> HasPaymentPassword(GetPayOrderInfoRequest request)
        {
            request.UserID = UID;
            return await XHService.HasPaymentPassword(request);
        }


        /// <summary>
        /// 支付订单 扣款接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> PayOrderCardConsume(PayOrderCardConsumeRequest request)
        {
            request.UserID = UID;
            return await XHService.PayOrderCardConsume(request);
        }

        [HttpPost]
        public async Task<ResponseModel<string>> GetPayConfig(GetUserInfoRequest request)
        {
            return await XHService.GetPayConfig(request);
        }


    }
}
