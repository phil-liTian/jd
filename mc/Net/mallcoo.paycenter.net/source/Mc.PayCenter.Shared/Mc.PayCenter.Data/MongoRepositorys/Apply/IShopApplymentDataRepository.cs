using Mc.PayCenter.Entity.Apply;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 商户进件材料仓储
    /// </summary>
    public interface IShopApplymentDataRepository : IMongoRepository<ShopApplymentData, string>
    {

    }
}
