using Mc.PayCenter.Entity.PayAccountConfig;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IShopApplyMentsInfoRepository : IMongoRepository<ShopApplyMentsInfo, long>
    {
        /// <summary>
        /// 更改进件状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task UpdateApplyMentState(ShopApplyMentsInfo model);


        Task<ShopApplyMentsInfo> GetShopApplyMentInfoByShopId(long shopId);

        /// <summary>
        /// 根据商户支付账号Id获取进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<ShopApplyMentsInfo> GetInfoByShopAccountId(long accountId);

        /// <summary>
        /// 更新进件信息中结算信息状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task UpdateSettleMentStatus(ShopApplyMentsInfo model);

        /// <summary>
        /// 获取所有的进件信息表
        /// </summary>
        /// <returns></returns>
        Task<List<ShopApplyMentsInfo>> GetAllInfosList();

        /// <summary>
        ///  重置进件刷数据(仅一次使用)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task UpdateApplyMentInfoData(ShopApplyMentsInfo model);

        /// <summary>
        /// 获取所有的进件信息
        /// </summary>
        /// <returns></returns>
        Task<List<ShopApplyMentsInfo>> QueryWxApplyInfoList();

        /// <summary>
        /// 删除进件信息
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        Task<bool> DeleteShopApplyMentsInfo(long shopAccountId);
    }
}
