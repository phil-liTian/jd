using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Custom
{
    /// <summary>
    /// 分销订货单 库存扣减记录
    /// </summary>
    public class PurchaseOrderRecordRepository : ShoppingMallCustomBaseRep_Mongo<PurchaseOrderRecord, long>
    {
    }
}
