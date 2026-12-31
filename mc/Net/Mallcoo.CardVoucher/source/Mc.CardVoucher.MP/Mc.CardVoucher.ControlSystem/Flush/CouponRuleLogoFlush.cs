using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.CardVoucher.MP.Service;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    /// <summary>
    /// 刷新券模板上的Logo
    /// </summary>
    public class CouponRuleLogoFlush
    {
        #region GetInstance
        private static Lazy<CouponRuleLogoFlush> _lazy => new Lazy<CouponRuleLogoFlush>(() => { return new CouponRuleLogoFlush(); });
        public static CouponRuleLogoFlush GetInstance => _lazy.Value;
        private CouponRuleLogoFlush() { }
        #endregion

        #region Init

        /// <summary>
        /// 商场信息-异步仓储
        /// </summary>
        private MallRepositoryAsync MallRepAsync => RepositoryContainer.Resolve<MallRepositoryAsync>();

        private CardVoucherRuleRepositoryAsync CouponRuleRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
        #endregion

        //每页获取的数量
        private const int PAGE_SIZE = 3000;

        Stopwatch sw = new Stopwatch();

        public async Task FlushLogo()
        {
            Console.WriteLine("开始处理，预计耗时 50 秒");
            sw.Restart();

            try
            {
                //刷新 商场Logo 到 券模板上
                await MallLogoHandle(1);

                sw.Stop();
                Console.WriteLine("恭喜，数据处理完成，共耗时“{0}”秒", ((double)sw.ElapsedMilliseconds / 1000));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private async Task MallLogoHandle(int pageIndex)
        {
            Console.WriteLine(string.Format("当前开始处理第“{0}”页的数据", pageIndex));

            #region 获取需要刷新logo的券模板集合
            int skipCount = (pageIndex - 1) * PAGE_SIZE;
            List<CardVoucherRule> couponRuleList = await CouponRuleRepAsync.GetListAsync(x => x.Verification == Enum.VerificationType.MallVerification, p => new { p.ID, p.MallID }, limit: PAGE_SIZE, skip: skipCount);
            if (couponRuleList == null || couponRuleList.Count == 0)
            {
                Console.WriteLine("再无数据需要处理，递归结束");
                return;
            }
            #endregion

            #region 获取规格MallID对应的商场集合
            IEnumerable<long> mallIDs = couponRuleList.Select(x => x.MallID);
            List<Mc.Mall.Entity.Mall> mallList = await MallRepAsync.GetListAsync(x => mallIDs.Contains(x.ID), p => new { p.ID, p.Logo });
            Dictionary<long, Mc.Mall.Entity.Mall> mall_Dic = mallList.ToDictionary(x => x.ID);
            #endregion

            foreach (var couponRule in couponRuleList)
            {
                //未找到券模板对应的商场 或 该券模板已经有设置过商场Logo，则不做后面的处理
                if (!mall_Dic.ContainsKey(couponRule.MallID) || !string.IsNullOrWhiteSpace(couponRule.MallLogo)) { continue; }

                await CouponRuleRepAsync.UpdateOneAsync(x => x.ID == couponRule.ID, u => u.Set(m => m.MallLogo, mall_Dic[couponRule.MallID].Logo));
            }

            Console.WriteLine(string.Format("本批次共处理“{0}”条数据", couponRuleList.Count));

            #region 开始处理下一批数据
            pageIndex++;
            await MallLogoHandle(pageIndex);
            #endregion
        }
    }
}
