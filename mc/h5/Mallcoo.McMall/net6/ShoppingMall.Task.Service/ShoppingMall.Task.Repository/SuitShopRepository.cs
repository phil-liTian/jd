using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 适用商户
    /// </summary>
    public class SuitShopRepository : ShoppingMallBaseRepository_Mongo<SuitShop, long>
    {
        public List<long> GetIds(List<long>targetIds, SuitShopType targetType=SuitShopType.XKCUN) {

            var filter = Filter.Where(x => targetIds.Contains(x.TargetId)&&x.TargetType== targetType);
            var project = Projection.Include(x => x.ID);

            return base.GetList(filter: filter, projection: project).Select(x => x.ID).ToList();
        }

        public List<SuitShop> GetList(List<long> targetIds, SuitShopType targetType = SuitShopType.XKCUN) {
            var filter = Filter.Where(x => targetIds.Contains(x.TargetId) && x.TargetType == targetType);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x=>x.Creator).Exclude(x=>x.CreatorID)
                .Exclude(x=>x.UpdateTime).Exclude(x=>x.Updator).Exclude(x=>x.UpdatorID);

            return base.GetList(filter: filter, projection: project).ToList();
        }
    }
}
