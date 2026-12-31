using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Deposit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Deposit
{
    public class DepositConfigRepo : CustomBaseRepository_Mongo<DepositConfig, long>
    {
        public async Task<DepositConfig> GetDepositConfig(long mallID)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID));
        }

    }
    public class DepositCouponOrderRepo : CustomBaseRepository_Mongo<DepositCouponOrder, long>
    {
        

    }

    public class DepositExchangeConfigRepo : CustomBaseRepository_Mongo<DepositExchangeConfig, long>
    {
        public async Task<DepositExchangeConfig> GetDepositExchangeConfig(long mallID)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID));
        }


    }


}
