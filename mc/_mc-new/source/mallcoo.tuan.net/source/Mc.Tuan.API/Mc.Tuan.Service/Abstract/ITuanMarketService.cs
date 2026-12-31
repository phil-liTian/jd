using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.TuanMarket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 团购促销活动相关查询
    /// </summary>
    public interface ITuanMarketService
    {
        /// <summary>
        /// 获取促销活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<MarketResponse> GetMarketList(GetMarketRequest request);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<HasMarketResponse> GetIsHasMarket(GetIsHasMarketRequest request);
        /// <summary>
        /// 根据商场ID或加商户ID集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GetConsumeCardListResponse> GetConsumeCardListResponse(GetMarketRequest request);
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GetRecommendPageListResponse> GetRecommendList(GetRecommendRequest request);

        Task<GetMarketListByIdListResponse> GetMarketListByIdList(GetMarketListByIdListRequest request);
    }
}
