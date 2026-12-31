using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.Enum.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Repository.Mongo;
using Mc.CardVoucher.MP.Repository.Log;
using MongoDB.Repository;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using MongoDB.Bson;

namespace Mc.CardVoucher.MP.Repository.Statistics
{
    /// <summary>
    /// 每日核销统计V2-异步仓储
    /// </summary>
    public class DailyVerifyStatisticsV2RepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<DailyVerifyStatisticsV2, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(DailyVerifyStatisticsV2);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 核销统计
        /// <summary>
        /// 核销统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="createTimeCount">日期的天数</param>
        /// <param name="sType">统计类别</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <param name="createTime">创建时间（刷数据用）</param>
        /// <returns></returns>
        public async Task<DailyVerifyStatisticsV2> Statistics(long mallID, long shopID, long cvrID, long createTimeCount
            , StatisticsType sType, int statisticCount = 1, DateTime? createTime = null)
        {
            DailyVerifyStatisticsV2 dvs = null;

            if (!createTime.HasValue)
            {
                createTime = DateTime.Now;
            }

            string only = string.Format("{0}_{1}_{2}_{3}_{4}", mallID, shopID, cvrID, (int)sType, createTimeCount);
            var filter = Filter.And(
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.MallID), mallID),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.ShopID), shopID),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.CVRID), cvrID),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.StatisticsType), sType),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.CreateTimeCount), createTimeCount),
                     Filter.Eq(nameof(DailyVerifyStatisticsV2.Only), only));
            var update = Update
                .Inc(nameof(DailyVerifyStatisticsV2.Count), statisticCount)
                .Set(nameof(DailyVerifyStatisticsV2.CreateTime), createTime.Value);
            try
            {
                dvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
            }
            catch (Exception)
            {
                #region 多线程时会导致重复报错，报错后表示有数据了，所以直接修改一次就行
                try
                {
                    dvs = await this.FindOneAndUpdateAsync(filter: filter, update: update);
                }
                catch { }
                #endregion
            }

            return dvs;
        }
        #endregion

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
                pValues = pValues.OrderByDescending(x => x.CancelCount).ToList();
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

    public class FlushRepeatModel
    {
        public string Only { get; set; }

        public int Count { get; set; }
    }
}
