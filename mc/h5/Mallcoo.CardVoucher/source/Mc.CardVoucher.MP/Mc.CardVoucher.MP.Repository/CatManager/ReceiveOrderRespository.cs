using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    ///// <summary>
    ///// 领取明细
    ///// </summary>
    //public class ReceiveOrderRespository : Ext_CardVoucherBaseRepositoryAsync_Mongo<ReceiveOrder, long>
    //{
    //    #region 查询
    //    /// <summary>
    //    /// 查询
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="freezeID">冻结ID</param>
    //    /// <returns></returns>
    //    public async Task<List<ReceiveOrder>> GetList_Async(long mallID,long userID,long freezeID)
    //    {
    //        var filter = Filter.Eq(nameof(ReceiveOrder.MallID), mallID) & Filter.Eq(nameof(ReceiveOrder.FreezeID), freezeID);
    //        if(userID>0)
    //        {
    //            filter = filter & Filter.Eq(nameof(ReceiveOrder.UserID), userID);
    //        }
    //        return await base.GetListAsync(filter: filter);
    //    }

    //    #endregion

    //    #region 判断是否已经增加记录
    //    /// <summary>
    //    /// 判断是否已经增加记录
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="guid">guid</param>
    //    /// <returns></returns>
    //    public async Task<bool> IsExists(long mallID,long userID,string guid)
    //    {
    //        var filter = Filter.Eq(nameof(ReceiveOrder.MallID), mallID) & Filter.Eq(nameof(ReceiveOrder.UserID), userID) & Filter.Eq(nameof(ReceiveOrder.GUID), guid);
    //        var findEn = await base.GetAsync(filter: filter);
    //        if (findEn != null) return true; else return false;                 
    //    }
    //    #endregion

    //}
}
