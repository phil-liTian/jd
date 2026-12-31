using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 商户进件数据仓储
    /// </summary>
    [DependencyIoc(typeof(IShopApplymentDataRepository))]
    public class ShopApplymentDataRepository : PayCenterBaseRepository<ShopApplymentData, string>, IShopApplymentDataRepository
    {

    }
}
