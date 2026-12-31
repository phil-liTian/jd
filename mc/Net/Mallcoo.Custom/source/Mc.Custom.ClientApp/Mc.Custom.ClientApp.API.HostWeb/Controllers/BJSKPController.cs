using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.BJSKP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class BJSKPController : BaseApiController
    {
        [HttpPost]
        [CheckUserToken]
        public async Task<PrepareVipProcPointCouponResponse> PrepareVipProcPointCoupon(PrepareVipProcPointCouponRequest request)
        {
            request.UID = UID;
            return await BJSKPService.PrepareVipProcPointCoupon(request);
        }

        /// <summary>
        /// 积分兑换详情
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ExchangeDetailResponse> ExchangeDetail(ExchangeDetailRequest request)
        {
            request.UID = UID;
            var res = await BJSKPService.ExchangeDetail(request);

            return res;
        }
        /// <summary>
        /// 获取验证码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<int>> GetCode(CheckCodeRequest request)
        {
            var res = await BJSKPService.GetCode(request,UID);
            return res;
        }
        /// <summary>
        /// 积分兑换(检查验证码是否正确)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> DoExchange(DoExchangeRequest request)
        {
            request.UID = UID;
            var res = await BJSKPService.DoExchange(request);
            return res;
        }

        /// <summary>
        /// 积分兑换明细列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ExchangeRecordResponse> GetExchangeRecord(ExchangeRecordRequest request)
        {
            request.UID = UID;
            var res = await BJSKPService.GetExchangeRecord(request);
            return res;
        }

        /// <summary>
        /// 获取会员礼金
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetVipCouponResponse> GetCouponMoney(CouponMoneyRequest request)
        {
            request.UID = UID;
            return await BJSKPService.GetCouponMoney(request);
        }


        //[HttpPost]
        //public async Task<string> ChangeRefID(dynamic request)
        //{
        //    string refid = request.RefID;
        //    var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new ClientUser.Service.ContractModel.UpdateMallCardRequest()
        //    {
        //        MallID = request.MallID,
        //        UID = request.UID,
        //        UpdateDic = new Dictionary<string, string>() { { "RefID", refid } }
        //    });
        //    return result.Code + result.Message;
        //}


        /// <summary>
        /// 获取动态二维码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetQRCodeResponse> GetQrCode(CouponMoneyRequest request)
        {
            request.UID = UID;
            return await BJSKPService.GetQrCode(request);
        }


    }
}
