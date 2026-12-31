using Mc.Incentive.Entity._201704;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.Repository._201704
{
    ///// <summary>
    ///// 2017年4月临时满赠用户领取记录-异步仓储
    ///// </summary>
    //public class UserGetRecord_201704RepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<UserGetRecord_201704, string>
    //{
    //    #region 新增用户领取记录

    //    /// <summary>
    //    /// 新增用户领取记录
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    public Task Add(UserGetRecord_201704 entity)
    //    {            
    //        entity.GetTime = DateTime.Now;
    //        return this.InsertAsync(entity, writeConcern: WriteConcern.Acknowledged);
    //    }

    //    #endregion

    //    #region 获取用户领取记录

    //    /// <summary>
    //    /// 获取用户领取记录
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="pprID">大POS盒子扫描积分记录ID</param>
    //    /// <returns></returns>
    //    public Task<UserGetRecord_201704> Get(long mallID, long userID, string pprID)
    //    {
    //        var id = mallID.ToString() + userID.ToString() + pprID + 0;
    //        var filter = Filter.And(
    //            Filter.Eq(nameof(UserGetRecord_201704.ID), id));
    //        return this.GetAsync(filter);
    //    }

    //    #endregion


    //}
}
