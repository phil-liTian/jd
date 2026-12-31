using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service.Common;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 券模板api
    /// </summary>
    public class RuleInfoController : BaseController
    {
        /// <summary>
        /// 分页获取可用券模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Result<List<GetRules_Out>>> GetRules(GetRulesParam request)
        {
            Result<List<GetRules_Out>> result = new Result<List<GetRules_Out>>();

            //入参处理
            request.Type = RuleHandle.SelViewGetType(CardVoucherType.None, request.Type);

            var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRulesAsync(request);

            //结果集拼接
            result.Code = (Code)res.Code;
            result.Message = res.Message;
            if (res.Data != null)
            {
                result.Count = res.Data.Count;
                result.Data = res.Data.GetRulesList;
            }
            return result;
        }
    }
}