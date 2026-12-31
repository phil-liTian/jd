using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 分销订单明细
    /// </summary>
    public class DistributionOrderDetailRepository : ShoppingMallBaseRepository_Mongo<DistributionOrderDetail, long>
    {

    }
}
