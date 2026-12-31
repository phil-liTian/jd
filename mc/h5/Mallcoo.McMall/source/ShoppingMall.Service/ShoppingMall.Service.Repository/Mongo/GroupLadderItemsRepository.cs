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
    /// <summary>
    /// 拼团阶梯内容表
    /// </summary>
    public class GroupLadderItemsRepository : ShoppingMallBaseRepository_Mongo<GroupLadderItems, long>
    {
        /// <summary>
        /// 获取阶梯内容表
        /// </summary>
        /// <param name="itemIds"></param>
        /// <returns></returns>
        public List<GroupLadderItems> GetList(List<long> itemIds) {
            var filter = Filter.Where(x => itemIds.Contains(x.GItemID) && x.Status==Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            return GetList(filter: filter, projection: project);
        }
    }
}
