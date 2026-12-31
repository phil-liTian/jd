using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ChangShaIFS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.CSIFS
{
    public class IFSShopBonusRuleRepository : CustomBaseRepository_Mongo<IFSShopConsumeBonusRule, long>
    {
        public async Task<IFSShopConsumeBonusRule> GetShopBonusRule(long mallID, long shopID)
        {
            return await base.GetAsync(s => s.MallID == mallID && !s.IsDel && s.Status == Enum.Common.Status.Normal && s.Shops.Any(f => f.ShopID == shopID));
        }
    }
}
