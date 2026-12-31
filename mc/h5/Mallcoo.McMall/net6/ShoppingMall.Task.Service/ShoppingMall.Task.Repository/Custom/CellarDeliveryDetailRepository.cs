using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 酒窖发货明细
    /// </summary>
    public class CellarDeliveryDetailRepository : ShoppingMallCustomBaseRep_Mongo<CellarDeliveryDetail, long>
    {
       
        /// <summary>
        /// 获取定制单明细列表（仅返回部分字段）
        /// </summary>
        /// <param name="corderDetailIds"></param>
        /// <returns></returns>
        public List<CellarDeliveryDetail> GetList(List<long> cellarIds)
        {
            var filter = Filter.Where(x => cellarIds.Contains(x.CellarID) &&x.DeliveryStatus==Enum.Custom.CDeliveryStatus.MakeTag);
            var project = Projection.Include(x => x.ID).Include(x => x.Quantity).Include(x=>x.CellarID);
            return GetList(filter: filter, projection: project);
        }
    }
}
