using Mc.Promotion.Code;
using Mc.Promotion.Service.ContractModel.Activity.Param;
using Mc.Promotion.Service.HostCore.Core;
using Microsoft.AspNetCore.Mvc;
namespace Mc.Promotion.Service.HostCore.Controllers
{
    /// <summary>
    /// 促销数据
    /// </summary>
    [Route("[controller]/[action]")]
    public class MarketController : BaseController
    {
        #region 业务
        private readonly MarketService marketService;
        public MarketController(MarketService marketService)
        {
            this.marketService = marketService;
        }
        #endregion

        #region 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据
        /// <summary>
        /// 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="usedForType">促销类型[1、活动；2、优惠]</param>
        /// <param name="shopIdList">商户集合</param>
        /// <param name="sortType">排序</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MarketResponse> GetMarketList(GetMarketRequest request)
        {
            if(request == null || request.MarketType > 2 || request.MarketType < 1 || request.MallID < 1)
            {
                return new MarketResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            return await marketService.GetMarketList(request: request, doMain: WebConfig.GetDemain());
        }
        #endregion

        #region 查询是否存在活动或者优惠
        /// <summary>
        /// 查询是否存在活动或者优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<HasMarketResponse> GetIsHasMarket(GetIsHasMarketRequest request)
        {
            if (request == null || request.MarketType > 2 || request.MarketType < 1 || request.MallID < 1)
            {
                return new HasMarketResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            return await marketService.GetIsHasMarket(request: request);
        }
        #endregion


        #region 根据商场ID或加商户ID集合
        /// <summary>
        /// 根据商场ID或加商户ID集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeCardListResponse> GetConsumeCardList(GetMarketRequest request)
        {
            return await marketService.GetConsumeCardList(request:request,doMain: WebConfig.GetDemain());
        }
        #endregion


        #region 根据名称+类型查询
        /// <summary>
        /// 根据名称+类型查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetRecommendPageListResponse> GetRecommendList(GetRecommendRequest request)
        {
            return await marketService.GetRecommendList(request);
        }

        #endregion

        #region 根据类型+Id集合查询
        /// <summary>
        /// Id集合查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMarketListByIdListResponse> GetMarketListByIdList(GetMarketListByIdListRequest request)
        {
            return await marketService.GetGetMarketItemList(request, doMain: WebConfig.GetDemain());
        }

        #endregion

        #region 查询报名记录
        /// <summary>
        /// 查询用户报名记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetSignListResponse> GetSignList(GetSignListRequest request)
        {
            return await marketService.GetSignList(request);
        }

        #endregion


        #region 根据优惠发放口令查询优惠
        /// <summary>
        /// 根据优惠发放口令查询优惠基本信息列表（最多10条）
        /// </summary>
        /// <param name="request">入参（商场ID + 优惠发放口令）</param>
        /// <returns>优惠基本信息列表</returns>
        [HttpPost]
        public async Task<GetPromotionByGrantCodeResponse> GetPromotionByGrantCode(GetPromotionByGrantCodeRequest request)
        {
            if (request == null || request.MallID < 1 || string.IsNullOrWhiteSpace(request.GrantCode))
            {
                return new GetPromotionByGrantCodeResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            return await marketService.GetPromotionByGrantCode(request);
        }

        #endregion


    }
}
