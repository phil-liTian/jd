using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.PayAccountConfig;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPayAccountConfigExtRepository : IMongoRepository<PayAccountConfigExt, string>
    {

        /// <summary>
        /// 支付账号扩展信息
        /// </summary>
        /// <param name="configExt"></param>
        /// <returns></returns>
        Task changeCmbNewPubKey(PayAccountConfigExt configExt);


        Task<List<PayAccountConfigExt>> GetExtByIds(List<string> ids);
    }
}
