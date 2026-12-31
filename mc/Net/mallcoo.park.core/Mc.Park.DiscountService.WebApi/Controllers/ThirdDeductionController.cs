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
    public class ThirdDeductionController : BaseApiController
    {
        //static DefaultDiscountFacotry defaultFacotry = new DefaultDiscountFacotry();
        //static GhHlgcDiscountFactory ghhlgcFactory = new GhHlgcDiscountFactory();
        //static YgxyDiscountFacotry ygxyFactory = new YgxyDiscountFacotry();
        //static CdWxcDiscountFactory cdwxcFactory = new CdWxcDiscountFactory();
        static HqgDiscountFactory hqgFacotry = new HqgDiscountFactory();
        //static XcDiscountFactory xcFactory = new XcDiscountFactory();
        //static FrDiscountFactory frDiscountFactory = new FrDiscountFactory();

        //[HttpPost]
        //public async Task<DeductStandardRightsResponse> DefaultDiscount(DeductStandardRightsRequest request)
        //{
        //    return await defaultFacotry.UseDiscounts(request);
        //}

        #region 港汇恒隆广场
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<DeductStandardRightsResponse> GhhlgcDiscount(DeductStandardRightsRequest request)
        //{
        //    return await ghhlgcFactory.UseDiscounts(request);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<DeductStandardRightsResponse> GhhlgcReward(DeductStandardRightsRequest request)
        //{
        //    return await ghhlgcFactory.UseRewards(request);
        //}
        #endregion

        #region 阳光新业
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<DeductStandardRightsResponse> YgxyDiscount(DeductStandardRightsRequest request)
        //{
        //    return await ygxyFactory.UseDiscounts(request);
        //}

        #endregion

        #region 万象城
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<DeductStandardRightsResponse> CdwxcDiscount(DeductStandardRightsRequest request)
        //{
        //    return await cdwxcFactory.UseDiscounts(request);
        //}

        #endregion

        /// <summary>
        /// 环球港
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DeductStandardRightsResponse> HqgDiscount(DeductStandardRightsRequest request)
        {
            return await hqgFacotry.UseDiscounts(request);
        }

  //      /// <summary>
  //      /// 新城
  //      /// </summary>
  //      /// <param name="request"></param>
  //      /// <returns></returns>
  //      [HttpPost]
  //      public async Task<DeductStandardRightsResponse> XcDiscount(DeductStandardRightsRequest request)
  //      {
  //          return await xcFactory.UseDiscounts(request);
  //      }

  //      /// <summary>
  //      /// 新城
  //      /// </summary>
  //      /// <param name="request"></param>
  //      /// <returns></returns>
		//[HttpPost]
  //      public async Task<DeductStandardRightsResponse> XcDiscountWithoutRules(DeductStandardRightsRequest request)
  //      {
  //          return await xcFactory.UseDiscountsWithoutRules(request);
  //      }

        ///// <summary>
        ///// 芙蓉新天地
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<DeductStandardRightsResponse> FRXTDBouns(DeductStandardRightsRequest request)
        //{
        //    return await frDiscountFactory.DeductFRXTDBouns(request);
        //}
    }
}
