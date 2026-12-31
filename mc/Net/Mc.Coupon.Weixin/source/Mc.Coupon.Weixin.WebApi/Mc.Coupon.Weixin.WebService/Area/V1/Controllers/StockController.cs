using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.Business;
using Mc.Coupon.Weixin.WebApi.Business.V1;
using Mc.Coupon.Weixin.WebApi.Code;
using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks;
using Mc.Coupon.Weixin.WebApi.Service.V1;
using Mc.Coupon.Weixin.WebService.Controllers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebService.Area.V1.Controllers
{
    /// <summary>
    /// 券规则
    /// </summary>
    [RoutePrefix("Coupon/Query/V1")]
    public class StockController : BaseController
    {
        private static CardVoucherRuleBusiness business = new CardVoucherRuleBusiness();
        private static ErrorLogService errService = new ErrorLogService();
        /// <summary>
        /// 券中心查询券规则列表（分页）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetRules")]
        public async Task<APIResponse<InnerGetRulesModel>> GetRuleListAsync(GetRulesParam request)
        {
            if (request == null || request.MallID <= 0)
            {
                return new APIResponse<InnerGetRulesModel>
                {
                    Code = APIClientCode.ParamError,
                    Message = APIClientCode.ParamError.Description()
                };
            }

            //更新当前商城所有的券信息 任务
            await MallRuleAsyncTaskService.GetInstance.AddTask(request.MallID);

            //try
            //{

            //    ////更新当前商城所有的券信息（停止状态的除外）
            //    //await business.UpdateRuleListAsync(request);
            //    ////再更新24小时内微信新建的券
            //    //await business.AsyncStockList(new AsyncStocksParam
            //    //{
            //    //    CreateStartTime = DateTime.Now.AddHours(-24),
            //    //    CreateEndTime = DateTime.Now
            //    //});
            //}
            //catch (Exception ex)
            //{
            //    await errService.InsertExceptionLogAsync("StockController.UpdateRuleListAsync", "券中心查询更新券批次出错", ex, JsonConvert.SerializeObject(request));
            //}
            //查询
            var result = await business.GetRuleListAsync(request);
            if (result.GetRulesList.Count > 0)
            {

                return new APIResponse<InnerGetRulesModel>
                {
                    Data = result,
                    Code = APIClientCode.Success
                };
            }
            else
            {

                return new APIResponse<InnerGetRulesModel>
                {
                    Data = result,
                    Code = APIClientCode.Failure
                };
            }

        }

        /// <summary>
        /// 券中心根据ID查询券规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetRuleList/ByIDs")]
        public async Task<APIResponse<List<InnerRuleInfoModel>>> GetRuleListByIDs(GetRuleListByIDsParam request)
        {
            if (request == null || request.RuleIDs == null || request.RuleIDs.Count() == 0)
            {
                return new APIResponse<List<InnerRuleInfoModel>>
                {
                    Code = APIClientCode.ParamError,
                    Message = APIClientCode.ParamError.Description()
                };
            }

            var result = await business.GetRuleListByIDAsync(request);

            return new APIResponse<List<InnerRuleInfoModel>>
            {
                Data = result,
                Code = APIClientCode.Success
            };

        }

        #region 获取支付签名
        [HttpGet]
        [Route("GetWxCouponPaySign")]
        public async Task<APIResponse<string>> GetWxCouponPaySign(long mallId)
        {
            return await CommpnBusiness.GetPaySign(mallId);
        }
        #endregion
    }
}
