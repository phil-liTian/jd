using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 转赠记录
    /// </summary>
    public class GiftRecordRepository : ShoppingMallCustomBaseRep_Mongo<GiftRecord, long>
    {
        
    }
}
