using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 寄存配置
    /// </summary>
    public class DepositConfigRepository : ShoppingMallCustomBaseRep_Mongo<DepositConfig, long>
    {
        /// <summary>
        /// 根据UniqueID获取配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uniqueID"></param>
        /// <returns></returns>
        public DepositConfig GetConfigByUniqueID(long mallID, string uniqueID) {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            filter = Filter.And(filter, Filter.ElemMatch(t => t.Items, x => x.UniqueID == uniqueID));
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status);
            return Get(filter:filter,projection:project);
        }

        /// <summary>
        /// 根据UniqueID获取配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uniqueID"></param>
        /// <returns></returns>
        public DepositConfig GetConfigByShopID(long mallID, long shopID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ShopID== shopID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status);
            return Get(filter: filter, projection: project);
        }
    }
}
