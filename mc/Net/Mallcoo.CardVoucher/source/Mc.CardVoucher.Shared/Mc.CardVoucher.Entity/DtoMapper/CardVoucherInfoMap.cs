using Dapper.FluentMap.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity.DtoMapper
{
    public class CardVoucherInfoMap : EntityMap<CardVoucherInfo>
    {
        public CardVoucherInfoMap()
        {
            Map(u => u.CardVoucherRuleID).ToColumn("cvrid");
            Map(u => u.PutInChannelID).ToColumn("picid");
            Map(u => u.PutInCouponManageID).ToColumn("picmid");
            Map(u => u.ThirdPartyItemID).ToColumn("tpiid");
        }
    }
}
