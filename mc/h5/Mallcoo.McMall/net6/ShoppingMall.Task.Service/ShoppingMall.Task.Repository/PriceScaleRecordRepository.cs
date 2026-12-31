using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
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
    /// 批量设置公共商品价格 比例记录 仓储
    /// </summary>
    public class PriceScaleRecordRepository : ShoppingMallBaseRepository_Mongo<PriceScaleRecord, string>
    { 
    }
}
