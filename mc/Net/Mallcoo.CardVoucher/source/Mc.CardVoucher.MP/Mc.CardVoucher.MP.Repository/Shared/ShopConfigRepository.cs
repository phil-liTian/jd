using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository.Shared
{
    /// <summary>
    /// 商户配置表-异步仓储
    /// </summary>
    public class ShopConfigRepositoryAsync : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.ShopConfig, long>
    {
        
    }
}
