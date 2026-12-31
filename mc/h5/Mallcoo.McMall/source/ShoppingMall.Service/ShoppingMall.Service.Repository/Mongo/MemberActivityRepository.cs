using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class MemberActivityRepository : ShoppingMallBaseRepository_Mongo<MemberActivity, long>
    {
        /// <summary>
        /// 获取活动基础信息集合
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<MemberActivity> GetListBase(System.Linq.Expressions.Expression<Func<MemberActivity, bool>> func)
        {
            var filter = Filter.Where(func);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.JoinItems)
                .Exclude(x => x.Status);
            return base.GetList(filter: filter, projection: project);
        }
    }
}
