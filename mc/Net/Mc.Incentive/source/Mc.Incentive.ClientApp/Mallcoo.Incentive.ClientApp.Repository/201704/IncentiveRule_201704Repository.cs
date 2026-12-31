using Mc.Incentive.Entity._201704;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.Repository._201704
{
    ///// <summary>
    ///// 2017年4月临时满赠规则-异步仓储
    ///// </summary>
    //public class IncentiveRule_201704RepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveRule_201704, long>
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 表名
    //    /// </summary>
    //    private const string TableName = nameof(IncentiveRule_201704);

    //    #endregion

    //    #region 获取正在进行的满赠

    //    /// <summary>
    //    /// 获取正在进行的满赠
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="money">消费金额</param>
    //    /// <param name="isNewUser">是否为新用户专享</param>
    //    /// <returns></returns>
    //    public Task<IncentiveRule_201704> Get(long mallID, double money, bool isNewUser)
    //    {
    //        var datetime = DateTime.Now;
    //        var filter = Filter.And(
    //            Filter.Eq(nameof(IncentiveRule_201704.MallID), mallID),
    //            Filter.Lte(nameof(IncentiveRule_201704.RuleList) + "." + nameof(Rule_201704.Money), money),
    //            Filter.Lte(nameof(IncentiveRule_201704.BeginTime), datetime),
    //            Filter.Gte(nameof(IncentiveRule_201704.EndTime), datetime),
    //            Filter.Eq(nameof(IncentiveRule_201704.IsNewUser), isNewUser));

    //        return this.GetAsync(filter, sort:Sort.Descending(nameof(IncentiveRule_201704.RuleList) + "." + nameof(Rule_201704.Money)));
    //    }

    //    #endregion
    //}

    ///// <summary>
    ///// 2017年4月临时满赠规则-同步仓储
    ///// </summary>
    //public class IncentiveRule_201704Repository : IncentiveBaseRepository_Mongo<IncentiveRule_201704, long>
    //{
    //    #region 新增满赠规则

    //    /// <summary>
    //    /// 新增满赠规则
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    public void Add(IncentiveRule_201704 entity)
    //    {
    //        this.Insert(entity);
    //    }

    //    #endregion
    //}
}
