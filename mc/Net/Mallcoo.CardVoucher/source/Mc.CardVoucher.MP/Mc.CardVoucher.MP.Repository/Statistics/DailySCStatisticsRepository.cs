using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository.Statistics
{
    /// <summary>
    /// 发券统计（每日）-异步仓储
    /// </summary>
    public class DailySCStatisticsRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<DailySendCouponStatistics, string>
    {
        #region 刷新重复的核销统计数据
        public async Task FlushRepeat()
        {
            #region 获取所有需要处理的重复数据
            var rawResult = await this.AggregateAsync<FlushRepeatModel, string>(null, m => m.Only, (g) => new FlushRepeatModel { Only = g.Key, Count = g.Count() });
            if (rawResult == null || rawResult.Count == 0)
            {
                Console.WriteLine("抱歉，当前未聚合到数据");
                return;
            }
            var result = rawResult.Where(x => x.Count > 1).ToList();
            if (result == null || result.Count == 0)
            {
                Console.WriteLine("恭喜，当前没有聚合到重复数据");
                return;
            }
            Console.WriteLine("共有“{0}”条重复数据需要处理", result.Count);
            #endregion

            #region 处理重复数据
            var onlyList = result.Select(x => x.Only);
            var pendingList = await this.GetListAsync(x => onlyList.Contains(x.Only));
            if (pendingList == null || pendingList.Count == 0)
            {
                Console.WriteLine("抱歉，根据重复Only没有获取到对应的统计数据");
                return;
            }
            var pendingDic = pendingList.GroupBy(x => x.Only).ToDictionary(x => x.Key);
            foreach (var pKey in pendingDic.Keys)
            {
                Console.WriteLine("开始处理“Only={0}”的重复数据", pKey);
                var pValues = pendingDic[pKey].ToList();
                if (pValues == null || pValues.Count() <= 1)
                {
                    Console.WriteLine("“Only={0}”的数据不重复，直接跳过，开始处理下一条数据", pKey);
                    continue;
                }
                var sumCount = pValues.Sum(x => x.Count);
                Console.WriteLine("“Only={0}”聚合后的Count是：{1}，准备更新数据的ID是：{2}", pKey, sumCount, pValues[0].ID);
                //将重复的count都组合起来，并将值赋给第一行
                var updateFilter = Filter.Where(x => x.ID == pValues[0].ID && x.Only == pValues[0].Only);
                var update = Update.Set(x => x.Count, sumCount);
                await this.UpdateOneAsync(filter: updateFilter, update: update);
                //将第二行及以后的重复数据都删除
                for (int i = 1; i < pValues.Count; i++)
                {
                    Console.WriteLine("开始将“ID={0}”的重复数据删除", pValues[i].ID);
                    await this.DeleteOneAsync(pValues[i].ID);
                }
            }
            #endregion
        }
        #endregion
    }
}
