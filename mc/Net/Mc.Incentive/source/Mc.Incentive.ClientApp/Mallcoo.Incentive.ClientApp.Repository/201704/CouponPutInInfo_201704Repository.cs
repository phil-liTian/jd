using Mc.Incentive.Entity._201704;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.ClientApp.Repository._201704
{
    ///// <summary>
    ///// 2017年4月临时满赠券投放信息-异步仓储
    ///// </summary>
    //public class CouponPutInInfo_201704RepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<CouponPutInInfo_201704, long>
    //{
    //    #region 获取满赠券投放信息

    //    /// <summary>
    //    /// 获取满赠券投放信息
    //    /// </summary>
    //    /// <param name="irID">满赠规则ID</param>
    //    /// <returns></returns>
    //    public Task<List<CouponPutInInfo_201704>> Get(long irID)
    //    {
    //        var filter = Filter.Eq(nameof(CouponPutInInfo_201704.IRID), irID);
    //        return this.GetListAsync(filter);
    //    }

    //    #endregion
    //}

    ///// <summary>
    ///// 2017年4月临时满赠券投放信息-同步仓储
    ///// </summary>
    //public class CouponPutInInfo_201704Repository : IncentiveBaseRepository_Mongo<CouponPutInInfo_201704, long>
    //{
    //    #region 新增满赠券投放信息

    //    /// <summary>
    //    /// 新增满赠券投放信息
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    public void Add(CouponPutInInfo_201704 entity)
    //    {
    //        this.Insert(entity);
    //    }

    //    #endregion

    //    #region 更新券投放数据

    //    /// <summary>
    //    /// 更新券投放数据
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    public void Modify(CouponPutInInfo_201704 entity)
    //    {
    //        var filter = Filter.Eq(nameof(entity.ID), entity.ID);
    //        var update = Update.Set(nameof(CouponPutInInfo_201704.PICMID), entity.PICMID);
    //        this.UpdateOne(filter, update);
    //    }

    //    #endregion
    //}
}
