using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.TuanMarket;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Host.Controllers
{
    /// <summary>
    /// 促销活动
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class MarketController : ControllerBase
    {
        #region 业务
        ITuanMarketService _tuanMarketService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanMarketService>();
        #endregion

        #region 获取团购促销列表
        /// <summary>
        /// 获取团购促销列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MarketResponse> GetMarketList(GetMarketRequest request)
        {
            return await _tuanMarketService.GetMarketList(request: request);
        }
        #endregion

        #region 判断是否存在团购
        /// <summary>
        /// 判断是否存在团购
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<HasMarketResponse> GetIsHasMarket(GetIsHasMarketRequest request)
        {
            return await _tuanMarketService.GetIsHasMarket(request: request);
        }
        #endregion

        #region 获取列表
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeCardListResponse> GetConsumeCardListResponse(GetMarketRequest request)
        {
            return await _tuanMarketService.GetConsumeCardListResponse(request: request);
        }
        #endregion

        #region 获取列表-消费AI后台 名称+类型
        /// <summary>
        /// 获取列表-消费AI后台-通过名称+类型
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetRecommendPageListResponse> GetRecommendList(GetRecommendRequest request)
        {
            return await _tuanMarketService.GetRecommendList(request: request);
        }
        #endregion

        #region 根据类型+Id集合查询
        [HttpPost]
        public async Task<GetMarketListByIdListResponse> GetMarketListByIdList(GetMarketListByIdListRequest request)
        {
            return await _tuanMarketService.GetMarketListByIdList(request);
        }
        #endregion
    }
}
