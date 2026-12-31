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
    /// 转赠记录
    /// </summary>
    public class GiftRecordRepository : ShoppingMallCustomBaseRep_Mongo<GiftRecord, long>
    {
        /// <summary>
        /// 获取转赠记录（仅返回部分字段）
        /// </summary>
        /// <param name="cellarIds"></param>
        /// <returns></returns>
        public List<GiftRecord> GetList(List<long> cellarIds)
        {
            var filter = Filter.Where(x => cellarIds.Contains(x.CellarID)&&x.GiftStatus==Enum.Custom.GiftStatus.Request);
            var project = Projection.Include(x => x.ID).Include(x => x.Quantity).Include(t=>t.CellarID);
            return GetList(filter: filter, projection: project);
        }
    }
}
