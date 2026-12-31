using Mc.Custom.Entity.ZhongDaGuoJi;
using Mc.Custom.MP.Repository.ZhongDaGuoJi;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.ZhongDaGuoJi
{
    public class ZhongDaGuoJiBusiness : BaseBusiness
    {
        private static ZDGJCouponExchangeRuleRepository CouponExchangeRule => RepositoryContainer.Resolve<ZDGJCouponExchangeRuleRepository>();

        private static ZDGJCouponExchangeRepository CouponExchange => RepositoryContainer.Resolve<ZDGJCouponExchangeRepository>();


        public static async Task<Tuple<List<ZDGJCouponExchange>, long>> GetZDGJCouponExchangeist(long mallID, string Mobile, string CardNo, DateTime? ExchangeTimeStart, DateTime? ExchangeTimeEnd, string ExchangeResult, int pageindex, int pagesize)
        {
            return await CouponExchange.GetZDGJCouponExchangeist(mallID, Mobile, CardNo, ExchangeTimeStart, ExchangeTimeEnd, ExchangeResult, pageindex, pagesize);
        }

        public static async Task<Tuple<List<ZDGJCouponExchange>, long>> GetZDGJCouponExchangeist(long mallID, string Mobile, string CardNo, DateTime? ExchangeTimeStart, DateTime? ExchangeTimeEnd, string ExchangeResult)
        {
            return await CouponExchange.GetZDGJCouponExchangeist(mallID, Mobile, CardNo, ExchangeTimeStart, ExchangeTimeEnd, ExchangeResult);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public static async Task<ZDGJCouponExchangeRule> GetCouponExchangeRuleByMallID(long MallID)
        {
            return await CouponExchangeRule.GetCouponExchangeRuleByMallID(MallID);
        }

        public static async Task<ZDGJCouponExchangeRule> GetCouponExchangeRuleByID(long ID)
        {
            return await CouponExchangeRule.GetCouponExchangeRuleByID(ID);
        }

        public static async Task AddCouponExchangeRule(ZDGJCouponExchangeRule couponExchangeRule)
        {
            await CouponExchangeRule.AddCouponExchangeRule(couponExchangeRule);
        }

        public static async Task UpdateCouponExchangeRule(ZDGJCouponExchangeRule couponExchangeRule)
        {
            await CouponExchangeRule.UpdateCouponExchangeRule(couponExchangeRule);
        }

        public static async Task DelCouponExchangeRule(ZDGJCouponExchangeRule couponExchangeRule)
        {
            await CouponExchangeRule.DelCouponExchangeRule(couponExchangeRule);
        }
    }
}
