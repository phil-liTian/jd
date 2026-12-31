using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.MP.Repository
{
    /// <summary>
    /// 领取明细
    /// </summary>
    [DependencyIoc(typeof(ReceiveOrderRespository))]
    public class ReceiveOrderRespository : CatCouponBaseRepositoryAsync_Mongo<ReceiveOrder, long>
    {
        #region 查询
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="freezeID">冻结ID</param>
        /// <returns></returns>
        public async Task<List<ReceiveOrder>> GetList_Async(long mallID,long userID,long freezeID)
        {
            var filter = Filter.Eq(nameof(ReceiveOrder.MallID), mallID) & Filter.Eq(nameof(ReceiveOrder.FreezeID), freezeID);
            if(userID>0)
            {
                filter = filter & Filter.Eq(nameof(ReceiveOrder.UserID), userID);
            }
            return await base.GetListAsync(filter: filter);
        }

        #endregion

        #region 判断是否已经增加记录
        /// <summary>
        /// 判断是否已经增加记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="guid">guid</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long mallID,long userID,string guid)
        {
            var filter = Filter.Eq(nameof(ReceiveOrder.MallID), mallID) & Filter.Eq(nameof(ReceiveOrder.UserID), userID) & Filter.Eq(nameof(ReceiveOrder.GUID), guid);
            var findEn = await base.GetAsync(filter: filter);
            if (findEn != null) return true; else return false;                 
        }
        #endregion

        //
        #region 数据导入

        /// <summary>
        /// 获取ID大于等于14124629的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<ReceiveOrder>> GetImportData()
        {
            var filter = Filter.Gte(nameof(ReceiveOrder.ID), 14124629);
            var list = await base.GetListAsync(filter: filter);
            return list;
        }
        #endregion
    }
}
