using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System.Collections.Generic;

namespace ShoppingMall.Service.Repository.Mongo
{
    /// <summary>
    /// 拼团内容表
    /// </summary>
    public class GroupItemsRepository : ShoppingMallBaseRepository_Mongo<GroupItems, long>
    {
        /// <summary>
        /// 获取拼团内容表
        /// </summary>
        /// <param name="gaIds"></param>
        /// <returns></returns>
        public List<GroupItems> GetList(List<long> gaIds)
        {
            var filter = Filter.Where(x => gaIds.Contains(x.GAID));
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            return GetList(filter: filter,projection:project);
        }
    }
}
