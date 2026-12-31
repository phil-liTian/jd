using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.WebApi.Filter;
using Mc.Park.DiscountService.WebApi.ThirdService;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.DiscountService.WebApi.Controllers
{
    [ParameterCheck]
    public class ThirdRollbackController : BaseApiController
    {
        //static GhHlgcDiscountFactory ghhlgcFactory = new GhHlgcDiscountFactory();
        static HqgDiscountFactory hqgFacotry = new HqgDiscountFactory();
        //static XcDiscountFactory xcFactory = new XcDiscountFactory();
        //static FrDiscountFactory frDiscountFactory = new FrDiscountFactory();

        ///// <summary>
        ///// 恒隆广场
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<RollbackStandardRightsResponse> GhhlgcDiscount(RollbackStandardRightsRequest request)
        //{
        //    return await ghhlgcFactory.RollbackDiscounts(request);
        //}

        ///// <summary>
        ///// 恒隆广场
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<RollbackStandardRightsResponse> GhhlgcReward(RollbackStandardRightsRequest request)
        //{
        //    return await ghhlgcFactory.RollbackDiscounts(request);
        //}

        /// <summary>
        /// 环球港
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RollbackStandardRightsResponse> HqgDiscount(RollbackStandardRightsRequest request)
        {
            return await hqgFacotry.RollbackDiscounts(request);
        }

        ///// <summary>
        ///// 新城
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<RollbackStandardRightsResponse> XcDiscount(RollbackStandardRightsRequest request)
        //{
        //    return await xcFactory.RollbackDiscounts(request);
        //}

        ///// <summary>
        ///// 芙蓉新天地
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<RollbackStandardRightsResponse> FRXTDBouns(RollbackStandardRightsRequest request)
        //{
        //    return await frDiscountFactory.RollbackFRXTDBouns(request);
        //}
    }
}
