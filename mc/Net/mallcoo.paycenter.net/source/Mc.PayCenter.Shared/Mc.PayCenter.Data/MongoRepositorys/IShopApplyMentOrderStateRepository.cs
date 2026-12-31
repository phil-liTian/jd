using Mc.PayCenter.Entity.PayAccountConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IShopApplyMentOrderStateRepository : IMongoRepository<ShopApplyMentOrderState, string>
    {
        /// <summary>
        /// 获取进件工单状态表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<ShopApplyMentOrderState>> GetByIds(List<string> ids);
    }
}
