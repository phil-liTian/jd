using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.ContractModel;
using Mc.ClientUser.App.Repository;
using Mc.Mall.Enum;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.App.Business.BonusCenter.Tactics
{
    /// <summary>
    /// pos盒子消费
    /// </summary>
    public class PosBoxSpendTac : BonusSuper
    {
        MallRepo mallRepo = UnitOfWork.Resolve<MallRepo>();
        ShopRepo shopRepo = UnitOfWork.Resolve<ShopRepo>();
        MBonusRuleRepo mBonusRuleRepo = UnitOfWork.Resolve<MBonusRuleRepo>();
        MallCardRepo mallCardRepo = UnitOfWork.Resolve<MallCardRepo>();

        public override Task<ResponseModel> Handling(long mallID, long shopID, long userID, BonusAction bac, string r, double? bonus, double? cost)
        {
            throw new NotImplementedException();
        }
    }
}
