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
    /// 给券模板上的激活状态字段赋默认值
    /// </summary>
    public class RuleActiveStatusFlush
    {
        #region GetInstance
        private static Lazy<RuleActiveStatusFlush> _lazy = new Lazy<RuleActiveStatusFlush>(() => { return new RuleActiveStatusFlush(); });
        public static RuleActiveStatusFlush GetInstance => _lazy.Value;
        private RuleActiveStatusFlush() { }
        #endregion

        #region Init
        private CardVoucherRuleRepositoryAsync ruleRepoAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
        #endregion


        Stopwatch sw = new Stopwatch();

        private const int LIMIT = 1000;

        private int sumCount = 0;

        /// <summary>
        /// 启动
        /// </summary>
        /// <returns></returns>
        public async Task Flush()
        {
            Console.WriteLine("欢迎使用【给券模板上的激活状态字段赋默认值】，开始处理");

            sw.Start();
            for (int i = 0; i < 600; i++)
            {
                long minID = i * LIMIT;
                long maxID = minID + LIMIT;

                await BatchHandle(minID, maxID);
            }
            sw.Stop();
            Console.WriteLine($"恭喜，全部执行完成，共实际修改 {sumCount} 条数据，共耗时 {sw.ElapsedMilliseconds / 1000} 秒");
        }

        /// <summary>
        /// 处理一批券模板数据
        /// </summary>
        /// <param name="minID">最小ID</param>
        /// <param name="maxID">最大ID</param>
        /// <returns></returns>
        private async Task BatchHandle(long minID, long maxID)
        {
            #region 获取需要处理的券模板数据
            List<CardVoucherRule> ruleList = await ruleRepoAsync.GetListByFlushActive(minID, maxID);
            if (!ruleList.Any())
            {
                Console.WriteLine("未获取到任何数据");
                return;
            }

            //获取当前批次的最大ID
            maxID = ruleList.Max(x => x.ID);

            //获取所有需要处理的数据
            List<CardVoucherRule> ruleNoneList = ruleList.Where(x => x.ActiveStatus == Enum.ActiveStatus.None).ToList();
            if (ruleNoneList == null || !ruleNoneList.Any())
            {
                Console.WriteLine($"本批次共获取到 {ruleList.Count} 条数据， 但没有数据需要处理");
                return;
            }
            #endregion

            #region 批量激活指定券
            IEnumerable<long> ruleIDs = ruleNoneList.Select(x => x.ID);
            await ruleRepoAsync.UpdateBatchActive(ruleIDs);
            Console.WriteLine($"ID：{minID} - {maxID} 处理完成，共处理 {ruleIDs.Count()} 条数据");
            sumCount += ruleIDs.Count();
            #endregion
        }
    }
}
