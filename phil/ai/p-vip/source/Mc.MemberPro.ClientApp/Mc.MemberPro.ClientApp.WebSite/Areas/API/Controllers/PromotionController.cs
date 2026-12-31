using Mc.MemberPro.ContractModel.ClientApp.Order;
using Mc.MemberPro.ContractModel;
using Mc.Mobile.API.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.MemberPro.ClientApp.Service;
using Mc.Park.DiscountCore.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 活动优惠核心接口
    /// </summary>
    public class PromotionController : BaseApiController
    {
        private readonly PromotionService promotionService;
        public PromotionController(PromotionService promotionService)
        {
            this.promotionService = promotionService;
        }

        #region 查询券权益信息
        /// <summary>
        /// 查询券权益信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return await promotionService.GetDiscounts(request);
        }
        #endregion

        #region 使用
        [HttpPost]
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            if (request == null)
            {
                return new DeductStandardRightsResponse() { Code = (int)Code.CodeEnum.Error, Message = "参数异常" };
            }
            return await promotionService.UseDiscounts(request);
        }
        #endregion

        #region 回滚
        [HttpPost]
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            if (request == null)
            {
                return new RollbackStandardRightsResponse() { Code = (int)Code.CodeEnum.Error, Message = "参数异常" };
            }

            //直接返回成功
            return await promotionService.RollbackDiscounts(request);
        }
        #endregion
    }
}