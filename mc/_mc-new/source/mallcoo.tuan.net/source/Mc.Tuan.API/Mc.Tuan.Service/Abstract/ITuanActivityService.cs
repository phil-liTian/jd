using Mc.Tuan.API.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service
{
    /// <summary>
    /// 团购营销活动服务
    /// </summary>
    public interface ITuanActivityService
    {
        /// <summary>
        /// 获取商品限购机会活动列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        Task<GetGoodsLimitActivityListResult> GetGoodsLimitChanceActivityList(GetGoodsLimitActivityListRequest param);


        /// <summary>
        /// 添加用户购买机会
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        Task<ResponseModel> AddUserExtraBuyChance(AddUserBuyChanceRequest param);

        /// <summary>
        /// 根据Ids获取商品限购机会活动列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        Task<TuanActivityListResult> GetTuanActivityListByIds(GetActivityListByIdsRequest param);
    }
}
