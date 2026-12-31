using Mc.Tuan.Enum;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IUserBuyCountRepository
    {
        /// <summary>
        /// 查询用户购买数量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<int> GetBuyCountAsync(long tuanId, long userId);
        /// <summary>
        /// 增加用户购买数量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="buyCount"></param>
        /// <returns></returns>
        Task<int> IncreBuyCountAsync(long tuanId, long userId, int buyCount);
        /// <summary>
        /// 减少用户购买数量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="buyCount"></param>
        /// <returns></returns>
        Task<int> DecreBuyCountAsync(long tuanId, long userId, int buyCount);

        int DecreBuyCount(long tuanId, long userId, int buyCount);

        /// <summary>
        /// 获取周期性限购用户购买数量
        /// </summary>
        /// <param name="tuanOffer"></param>
        /// <param name="userId"></param>
        /// <param name="buyLimitType"></param>
        /// <returns></returns>
        Task<int> GetTuanUserBuyCountAsync(long tuanId, long userId, int buyLimit, BuyLimitType buyLimitType);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="buyCount"></param>
        /// <param name="buyLimitType"></param>
        /// <returns></returns>
        Task<int> IncreTuanBuyCountAsync(long tuanId, long userId, int buyCount, BuyLimitType buyLimitType, DateTime createTime);

        /// <summary>
        /// 减少团购购买次数
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="buyCount"></param>
        /// <param name="buyLimitType"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        Task<int> DecreTuanBuyCountAsync(long tuanId, long userId, int buyCount, BuyLimitType buyLimitType, DateTime createTime);
    }
}
