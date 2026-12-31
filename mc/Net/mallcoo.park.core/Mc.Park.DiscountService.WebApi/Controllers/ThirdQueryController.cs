using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.WebApi.Filter;
using Mc.Park.DiscountService.WebApi.StandardService;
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
    public class ThirdQueryController : BaseApiController
    {
        //static DefaultDiscountFacotry defaultFacotry = new DefaultDiscountFacotry();
        //static GhHlgcDiscountFactory ghhlgcFactory = new GhHlgcDiscountFactory();
        //static YgxyDiscountFacotry ygxyFactory = new YgxyDiscountFacotry();
        //static CdWxcDiscountFactory cdwxcFactory = new CdWxcDiscountFactory();
        static HqgDiscountFactory hqgFacotry = new HqgDiscountFactory();
        //static XcDiscountFactory xcFactory = new XcDiscountFactory();
        //static FrDiscountFactory frDiscountFactory = new FrDiscountFactory();

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<GetStandardRightsResponse> DefaultDiscount(GetStandardRightsRequest request)
        //{
        //    return await defaultFacotry.GetDiscounts(request);
        //}

        #region 港汇恒隆广场
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<GetStandardRightsResponse> GhhlgcDiscount(GetStandardRightsRequest request)
        //{
        //    return await ghhlgcFactory.GetDiscounts(request);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<GetStandardRightsResponse> GhhlgcReward(GetStandardRightsRequest request)
        //{
        //    return await ghhlgcFactory.GetRewards(request);
        //}
        #endregion

        #region 阳光新业
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<GetStandardRightsResponse> YgxyDiscount(GetStandardRightsRequest request)
        //{
        //    return await ygxyFactory.GetDiscounts(request);
        //}

        #endregion

        #region 万象城
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<GetStandardRightsResponse> CdWxcDiscount(GetStandardRightsRequest request)
        //{
        //    return await cdwxcFactory.GetDiscounts(request);
        //}

        #endregion

        /// <summary>
        /// 环球港
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> HqgDiscount(GetStandardRightsRequest request)
        {
            return await hqgFacotry.GetDiscounts(request);
        }

        ///// <summary>
        ///// 新城
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<GetStandardRightsResponse> XcDiscount(GetStandardRightsRequest request)
        //{
        //    return await xcFactory.GetDiscounts(request);
        //}

        ///// <summary>
        ///// 新城
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<GetStandardRightsResponse> XcDiscountWithoutRules(GetStandardRightsRequest request)
        //{
        //    return await xcFactory.GetDiscountsWithoutRules(request);
        //}

        ///// <summary>
        ///// 芙蓉新天地
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<GetStandardRightsResponse> FRXTDBouns(GetStandardRightsRequest request)
        //{
        //    return await frDiscountFactory.GetFRXTDBouns(request);
        //}
    }
}
