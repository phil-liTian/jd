using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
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
    /// 券模板有效期数据处理
    /// </summary>
    public class CouponRuleIndateFlush
    {
        #region GetInstance
        private static Lazy<CouponRuleIndateFlush> _lazy = new Lazy<CouponRuleIndateFlush>(() => { return new CouponRuleIndateFlush(); });
        public static CouponRuleIndateFlush GetInstance => _lazy.Value;
        private CouponRuleIndateFlush() { }
        #endregion

        #region Init
        /// <summary>
        /// 券模板仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync CouponRuleRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
        #endregion

        //每页获取的数量
        private const int PAGE_SIZE = 3000;

        private readonly Stopwatch sw = new Stopwatch();

        private readonly ParallelOptions parallelOptions = new ParallelOptions() { MaxDegreeOfParallelism = 10 };

        /// <summary>
        /// 刷新券模板有效期
        /// </summary>
        /// <returns></returns>
        public async Task FlushIndate()
        {
            Console.WriteLine("开始处理，预计耗时 30 秒");
            sw.Restart();

            try
            {
                //刷新 新的券模板有效期
                await IndateHandle(1);

                sw.Stop();
                Console.WriteLine("恭喜，数据处理完成，共耗时“{0}”秒", ((double)sw.ElapsedMilliseconds / 1000));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        /// <summary>
        /// 券模板有效期数据
        /// </summary>
        /// <param name="pageIndex">当前页码</param>
        /// <returns></returns>
        private async Task IndateHandle(int pageIndex)
        {
            #region 获取需要处理的券模板集合
            int skipCount = (pageIndex - 1) * PAGE_SIZE;
            List<CardVoucherRule> couponRuleList = await CouponRuleRepAsync.GetListAsync(x => true, p => new
            { p.ID, p.MallID, p.IsEmptyValidityDate, p.IsFixedDate, p.IndateType }, limit: PAGE_SIZE, skip: skipCount);
            Console.WriteLine(string.Format("当前开始处理第“{0}”页的数据，本批次共获取到“{1}”条数据", pageIndex, couponRuleList.Count));
            if (couponRuleList.Count == 0)
            {
                Console.WriteLine("再无数据需要处理，开始等待新数据进入（请勿关闭此控制台）");
                System.Threading.Thread.Sleep(1000);

                #region 回退一页，重新递归
                pageIndex--;
                await IndateHandle(pageIndex);
                #endregion
            }
            #endregion

            Parallel.ForEach(couponRuleList, parallelOptions, couponRule =>
            {
                if (couponRule.IndateType == Enum.IndateType.None)
                {
                    //新的券模板有效期类型转换
                    IndateConvert(couponRule);

                    //更新数据库
                    CouponRuleRepAsync.UpdateOneAsync(x => x.ID == couponRule.ID, u => u.Set(x => x.IndateType, couponRule.IndateType)).Wait();
                }
            });

            Console.WriteLine(string.Format("本批次共处理“{0}”条数据（包含过滤掉的）", couponRuleList.Count));

            #region 开始处理下一批数据
            pageIndex++;
            await IndateHandle(pageIndex);
            #endregion
        }

        /// <summary>
        /// 新的券模板有效期类型转换
        /// </summary>
        /// <param name="rule">券模板</param>
        /// <returns></returns>
        private void IndateConvert(CardVoucherRule rule)
        {
            if (rule.IsEmptyValidityDate)
            {
                rule.IndateType = Enum.IndateType.Empty;
                return;
            }

            if (rule.IsFixedDate)
            {
                rule.IndateType = Enum.IndateType.Fixed;
            }
            else
            {
                rule.IndateType = Enum.IndateType.RelativeDays;
            }
        }
    }
}
