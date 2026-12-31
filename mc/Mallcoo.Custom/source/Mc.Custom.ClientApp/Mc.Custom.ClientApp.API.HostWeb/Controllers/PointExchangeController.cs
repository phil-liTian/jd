using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class PointExchangeController : BaseApiController
    {
        private static PointExchangeService peService = new PointExchangeService();

        /// <summary>
        /// 积分兑换详情
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<ExchangeDetailResponse> ExchangeDetail(ExchangeDetailRequest request)
        {
            request.UID = UID;
            var res = await peService.ExchangeDetail(request);

            return res;
        }

        /// <summary>
        /// 积分兑换确认
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<double>> DoExchangeConfirm(DoExchangeRequest request)
        {
            request.UID = UID;
            var res = await peService.DoExchangeConfirm(request);
            return res;
        }

        /// <summary>
        /// 获取验证码
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<int>> GetCode(CheckCodeRequest request)
        {
            request.UID = UID;
            var res = await peService.GetCode(request);
            return res;
        }

        /// <summary>
        /// 积分兑换(检查验证码是否正确)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> DoExchange(DoExchangeRequest request)
        {
            request.UID = UID;
            var res = await peService.DoExchange(request);
            return res;
        }

        /// <summary>
        /// 获取会员礼金
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<double>> GetCouponMoney(CouponMoneyRequest request)
        {
            request.UID = UID;
            var res = await peService.GetCouponMoney(request);
            return res;
        }

        /// <summary>
        /// 积分兑换明细列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<ExchangeRecordResponse> GetExchangeRecord(ExchangeRecordRequest request)
        {
            request.UID = UID;
            var res = await peService.GetExchangeRecord(request);
            return res;
        }

        /// <summary>
        /// 测试
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<long>> Test()
        {
            var res = new ResponseModel<long>();
            res.Code = 1;
            res.Data = UID;
            return res;
        }
    }
}
