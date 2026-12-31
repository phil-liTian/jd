using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    ///// <summary>
    ///// 猫管家投放管理
    ///// </summary>
    //public class CatPutInCouponManageRespository : Ext_CardVoucherBaseRepositoryAsync_Mongo<CatPutInCouponManage, long>
    //{
    //    #region 查询 索引PICMID
    //    /// <summary>
    //    /// 通过投放ID查询
    //    /// </summary>
    //    /// <param name="picmid">投放ID</param>
    //    /// <returns></returns>
    //    public async Task<CatPutInCouponManage> GetByPICMID(long mallID, long picmid)
    //    {
    //        return await base.GetAsync(x => x.MallID == mallID && x.PICMID == picmid);
    //    }
    //    #endregion

    //    #region 查询 索引PICMID
    //    /// <summary>
    //    /// 通过投放ID查询
    //    /// </summary>
    //    /// <param name="picmid">投放ID</param>
    //    /// <returns></returns>
    //    public async Task<List<CatPutInCouponManage>> GetListByPICMID(long mallID, List<long> picmid)
    //    {
    //        return await base.GetListAsync(x => x.MallID == mallID && picmid.Contains(x.PICMID));
    //    }
    //    #endregion

    //    #region 新增
    //    /// <summary>
    //    /// 插入数据
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    public async Task Insert_Async(CatPutInCouponManage entity)
    //    {
    //        await base.InsertAsync(entity);
    //    }

    //    #endregion 

    //    #region 修改
    //    /// <summary>
    //    /// 修改库存
    //    /// </summary>
    //    /// <param name="mallId">商场ID</param>
    //    /// <param name="picmid">投放ID</param>
    //    /// <param name="storeCount">投放数量</param>
    //    /// <returns></returns>
    //    public async Task<CatPutInCouponManage> ModifyManage(long mallId, long picmid, int storeCount)
    //    {
    //        var filter = Filter.Eq(nameof(CatPutInCouponManage.MallID), mallId) & Filter.Eq(nameof(CatPutInCouponManage.PICMID), picmid);
    //        if (storeCount < 0)
    //        {
    //            filter = filter & Filter.Gte(nameof(CatPutInCouponManage.StoreOverCount), (0 - storeCount));
    //        }
    //        var update = Update.Inc(nameof(CatPutInCouponManage.StoreCount), storeCount).Inc(nameof(CatPutInCouponManage.StoreOverCount), storeCount);
    //        return await base.FindOneAndUpdateAsync(filter: filter, update: update);
    //    }

    //    /// <summary>
    //    /// 修改剩余(冻结时)
    //    /// </summary>
    //    /// <param name="mallId">商场ID</param>
    //    /// <param name="picmid">投放ID</param>
    //    /// <param name="storeCount">减少剩余数量</param>
    //    /// <param name="isReset">是否冻结失败返还 是返还:true；不是返还:false</param>
    //    /// <returns></returns>
    //    public async Task<CatPutInCouponManage> ReceiveCoupon(long mallId, long picmid, int storeCount, bool isReset = false)
    //    {
    //        if (isReset)
    //        {
    //            storeCount = storeCount < 0 ? (0 - storeCount) : storeCount;
    //        }
    //        else
    //        {
    //            storeCount = storeCount > 0 ? (0 - storeCount) : storeCount;
    //        }
    //        var filter = Filter.Eq(nameof(CatPutInCouponManage.MallID), mallId) & Filter.Eq(nameof(CatPutInCouponManage.PICMID), picmid);
    //        if (storeCount < 0)
    //        {
    //            filter = filter & Filter.Gte(nameof(CatPutInCouponManage.StoreOverCount), (0 - storeCount));
    //        }
    //        var update = Update.Inc(nameof(CatPutInCouponManage.StoreOverCount), storeCount);
    //        return await base.FindOneAndUpdateAsync(filter: filter, update: update);
    //    }



    //    #endregion


    //    #region 根据PICMID查询查询
    //    /// <summary>
    //    /// 通过投放ID查询
    //    /// </summary>
    //    /// <param name="picmid">投放ID</param>
    //    /// <returns></returns>
    //    public async Task<List<CatPutInCouponManage>> GetListByPICMIDList(List<long> picmidList)
    //    {
    //        var filter = Filter.In(nameof(CatPutInCouponManage.PICMID), picmidList);
    //        return await base.GetListAsync(filter: filter);
    //    }
    //    #endregion

    //}
}
