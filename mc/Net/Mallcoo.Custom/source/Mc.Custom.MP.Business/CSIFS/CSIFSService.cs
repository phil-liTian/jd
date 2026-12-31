using Mc.Custom.Entity.ChangShaIFS;
using Mc.Custom.Entity.CommonModel;
using Mc.Custom.MP.Repository.CSIFS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.CSIFS
{
    public class CSIFSService : BaseBusiness
    {
        private static IFSShopBonusRuleRepository DBIFSShopBonusRule => MongoDB.Repository.RepositoryContainer.Resolve<IFSShopBonusRuleRepository>();

        private static IFSUserGiveBonusRecordRepository DBIFSUserGiveBonusRecord => MongoDB.Repository.RepositoryContainer.Resolve<IFSUserGiveBonusRecordRepository>();

        public static async Task CreateIFSShopBonusRule(IFSShopConsumeBonusRule consumeBonusRule)
        {
            consumeBonusRule.Status = Enum.Common.Status.Normal;
            consumeBonusRule.CreateTime = DateTime.Now;
            consumeBonusRule.UpdateTime = DateTime.Now;
            await DBIFSShopBonusRule.InsertAsync(consumeBonusRule);
        }

        public static async Task<Tuple<bool, string>> HasShopBonusRule(IFSShopConsumeBonusRule consumeBonusRule)
        {
            var consumeBonusRules = await DBIFSShopBonusRule.GetListAsync(s => s.Status == Enum.Common.Status.Normal);
            if (consumeBonusRule.ID > 0)
            {
                consumeBonusRules = consumeBonusRules.Where(s => s.ID != consumeBonusRule.ID).ToList();
            }
            string ruleName = "";
            var isHas = false; string shopName = "";
            if (consumeBonusRules == null || !consumeBonusRules.Any())
            {
                return new Tuple<bool, string>(isHas, "");
            }
            consumeBonusRules.ForEach(s =>
            {
                var list = s.Shops.Intersect(consumeBonusRule.Shops, new ShopInfoComparer()).ToList();
                if (list != null && list.Any())
                {
                    isHas = true;
                    shopName = string.Join(",", list.Select(x => x.ShopName));
                    ruleName += s.RuleTitle;
                }
            });
            return new Tuple<bool, string>(isHas, shopName + "已添加积分规则。" + ruleName + "已存在相同商户。");
        }

        public static async Task UpdateIFSShopBonusRule(IFSShopConsumeBonusRule consumeBonusRule)
        {
            await DBIFSShopBonusRule.UpdateOneAsync(s => s.ID == consumeBonusRule.ID, consumeBonusRule);
        }

        public static async Task<IFSShopConsumeBonusRule> GetIFSShopBonusRule(long ID)
        {
            return await DBIFSShopBonusRule.GetShopBonusRule(ID);
        }

        public static IFSShopConsumeBonusRule GetIFSShopBonusRule()
        {
            return new IFSShopConsumeBonusRule();
        }

        public static async Task<Tuple<List<IFSShopConsumeBonusRule>, long>> GetIFSShopBonusRules(long mallID, string ruleTitle, string shopName, int pageindex, int pagesize)
        {
            return await DBIFSShopBonusRule.GetShopBonusRules(mallID, ruleTitle, shopName, pageindex, pagesize);
        }

        public static async Task DeleteStatusShopBonusRule(long ID, long userID, string userName)
        {
            await DBIFSShopBonusRule.DeleteStatusShopBonusRule(ID, userID, userName);
        }

        public static async Task FreezedShopBonusRule(long ID, long userID, string userName)
        {
            await DBIFSShopBonusRule.FreezedShopBonusRule(ID, userID, userName);
        }

        public static async Task NormalShopBonusRule(long ID, long userID, string userName)
        {
            await DBIFSShopBonusRule.NormalShopBonusRule(ID, userID, userName);
        }

        public static async Task<Tuple<List<IFSUserGiveBonusRecord>, long>> GetIFSUserGiveBonusRecords(long mallID, string userID, string cardNo, string shopName, string ruleTitle, DateTime? StartTime, DateTime? EndTime, string GiveBonus, bool? Result, int pageindex, int pagesize)
        {
            return await DBIFSUserGiveBonusRecord.GetGiveBonusRecords(mallID, userID, cardNo, shopName, ruleTitle, StartTime, EndTime, GiveBonus, Result, pageindex, pagesize);
        }

        public static async Task<Tuple<List<IFSUserGiveBonusRecord>, long>> GetIFSUserGiveBonusRecords(long mallID, string userID, string cardNo, string shopName, string ruleTitle, DateTime? StartTime, DateTime? EndTime, string GiveBonus, bool? Result)
        {
            return await DBIFSUserGiveBonusRecord.GetGiveBonusRecords(mallID, userID, cardNo, shopName, ruleTitle, StartTime, EndTime, GiveBonus, Result);
        }

    }

    public class ShopInfoComparer : IEqualityComparer<ShopInfo>
    {
        public bool Equals(ShopInfo x, ShopInfo y)
        {
            if (x == null || y == null)
            {
                return false;
            }
            if (x.ShopID == y.ShopID)
            {
                return true;
            }
            return false;
        }

        public int GetHashCode(ShopInfo obj)
        {
            if (obj == null)
            {
                return 0;
            }
            return obj.ShopID.GetHashCode();
        }
    }
}
