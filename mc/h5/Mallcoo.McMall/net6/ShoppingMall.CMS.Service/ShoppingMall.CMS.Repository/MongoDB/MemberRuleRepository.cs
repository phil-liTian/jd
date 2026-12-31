using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 勋章活动规则表
    /// </summary>
    public class MemberRuleRepository : ShoppingMallBaseRepository_Mongo<MemberRule, long>
    {

        /// <summary>
        /// 根据活动id集合获取活动规则
        /// </summary>
        /// <param name="actIds"></param>
        /// <returns></returns>
        public List<MemberRule> GetListByIds(List<long> actIds) {
            var filter = Filter.Where(x => x.Status == Mc.Mall.Enum.Status.Normal&&actIds.Contains(x.ActivityId));
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID)
                .Exclude(x=>x.Status);
            var sort = Sort.Ascending(x => x.ID);
            return base.GetList(filter: filter, projection: project,sort: sort);
        }
    }
}
