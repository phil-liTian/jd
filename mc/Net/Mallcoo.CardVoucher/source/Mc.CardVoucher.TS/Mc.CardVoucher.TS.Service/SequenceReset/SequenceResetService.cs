using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.Rule;
using Mc.HF.ContractModels;
using MallCoo.Framework.MongoDB;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.SequenceReset
{
    /// <summary>
    /// 自增ID序列重置任务：当 _Sequence 计数器进入指定区间时，跳过已被占用的ID区间。
    /// 幂等由“区间闸门 [下界, 目标值)”保证：跳到目标值后计数器越过上界，条件不再成立，永不重复触发。
    /// </summary>
    public class SequenceResetService
    {
        #region GetInstance
        private static readonly Lazy<SequenceResetService> _lazy = new Lazy<SequenceResetService>(() => new SequenceResetService());
        public static SequenceResetService GetInstance => _lazy.Value;
        private SequenceResetService() { }
        #endregion

        #region 序列区间常量

        /// <summary>CardVoucherRule 触发下界（提前触发，避免撞线）</summary>
        private const long CVR_LOWER = 5900000L;
        /// <summary>CardVoucherRule 目标起始值（=上界闸门），600w-7000w 区间已被占用</summary>
        private const long CVR_TARGET = 70000000L;

        /// <summary>CardVoucherInfo 触发下界</summary>
        private const long CVI_LOWER = 19190000000L;
        /// <summary>CardVoucherInfo 目标起始值（=上界闸门）</summary>
        private const long CVI_TARGET = 19220000000L;

        #endregion

        #region 仓储

        private CardVoucherRuleRepositoryAsync cvrRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        #endregion

        /// <summary>
        /// 执行任务
        /// </summary>
        public async Task<JobResponse<string>> Work()
        {
            var ruleMsg = await TryReset(cvrRepAsync, CVR_LOWER, CVR_TARGET).ConfigureAwait(false);
            var infoMsg = await TryReset(cviRepAsync, CVI_LOWER, CVI_TARGET).ConfigureAwait(false);

            return JobResponse.Ok(null, $"CardVoucherRule:{ruleMsg}; CardVoucherInfo:{infoMsg}");
        }

        /// <summary>
        /// 读取指定仓储对应的 _Sequence 计数器，落在 [lower, target) 区间时用 CreateIncIDAsync 跳到目标值。
        /// </summary>
        /// <param name="repo">MongoDB 仓储（提供 Database）</param>
        /// <param name="lower">触发下界（含）</param>
        /// <param name="target">目标起始值（=上界闸门，不含）</param>
        /// <returns>本条处理结果描述</returns>
        private async Task<string> TryReset<TEntity>(MongoBaseRepository<TEntity, long> repo, long lower, long target)
            where TEntity : class, global::Repository.IEntity.IEntity<long>, new()
        {
            // 集合名 = 实体类型名（仓储惯例）
            string collectionName = typeof(TEntity).Name;

            // 直接读 _Sequence 计数器（权威当前值，与表数据是否落库无关）
            var seqColl = repo.Database.GetCollection<BsonDocument>("_Sequence");
            var filter = Builders<BsonDocument>.Filter.Eq("_id", collectionName);
            var doc = await seqColl.Find(filter).FirstOrDefaultAsync().ConfigureAwait(false);

            if (doc == null)
            {
                return "序列不存在,跳过";
            }

            long cur = doc.GetValue("IncID", (BsonValue)0L).ToInt64();

            // 区间闸门：只有落在 [lower, target) 内才跳，跳完 cur 越过 target 上界后条件失效
            if (cur < lower || cur >= target)
            {
                return $"当前值{cur},不在区间[{lower},{target}),未处理";
            }

            long inc = target - cur; // 恒为正
            await repo.CreateIncIDAsync(inc).ConfigureAwait(false);

            return $"当前值{cur},已跳至{target}(inc={inc})";
        }
    }
}
