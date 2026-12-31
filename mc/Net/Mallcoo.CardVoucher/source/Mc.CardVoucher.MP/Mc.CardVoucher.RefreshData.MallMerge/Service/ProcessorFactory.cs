using System;
using System.Collections.Generic;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.CouponCenter;
using Mc.CardVoucher.Entity.Info;
using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.RefreshData.MallMerge.Repository;

namespace Mc.CardVoucher.RefreshData.MallMerge.Service
{
    /// <summary>按表名构建处理单元（每区间一个新实例）。</summary>
    public static class ProcessorFactory
    {
        /// <summary>独立处理（自身分页/区间）的表。</summary>
        public static readonly string[] AllTables =
        {
            "PutInChannel", "CardVoucherRule", "PutInCouponManage",
            "CardVoucherInfo", "CouponAffiliateV2",
            // 第二轮：Doris 按 OperatorMallID、id 降序查询，每个 ID 同时更新冷热表。
            "CardVoucherInfo_OperatorMallID",
            // 临时轮：JoinMallIDList 含源商场、但 MallID 已不是源的行（Doris array_contains 全表扫，id 升序游标）
            "CardVoucherInfo_JoinMallIDList",
            // 冷表 MallID 轮仍单独走 Mongo 索引消费，关联键为 [rel-history]。
            "CardVoucherInfo_history_MallID",
            "EDGetCouponRecord", "UserEDGetCouponRecord", "UserGetCouponRecord",
            "ThirdPartyVCode",
            "DailySendCouponStatistics", "TotalSendCouponStatistics",
            "DailyVerifyStatisticsV2", "TotalVerifyStatisticsV2",
            "CouponExpireTask", "CouponDonationInfo",
            "CouponBeToExpireTimeRecord", "VerificationRule"
        };

        /// <summary>
        /// 第四轮：唯一索引冲突行的合并入口（删源行、把 Count 累加到目标行）。
        /// 不进 AllTables——不配 Batches 时默认不跑，避免与第一轮同时操作同一批源行。
        /// </summary>
        public static readonly string[] MergeTables =
        {
            "EDGetCouponRecord_Merge",
            "DailySendCouponStatistics_Merge", "TotalSendCouponStatistics_Merge",
            "DailyVerifyStatisticsV2_Merge", "TotalVerifyStatisticsV2_Merge"
        };

        /// <summary>由父表驱动、不独立分页的关联表（列在 Tables 中也需忽略）。</summary>
        public static readonly HashSet<string> RelatedOnlyTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CouponLifeCycle", "CouponRule"
        };

        /// <summary>不支持 ID 区间拆分的表（MallID 索引消费式，或由 Doris 驱动）。</summary>
        public static readonly HashSet<string> NoRangeTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CardVoucherInfo", "CardVoucherInfo_history_MallID",
            "CardVoucherInfo_OperatorMallID",
            "CardVoucherInfo_JoinMallIDList",
            "CouponExpireTask", "DailySendCouponStatistics", "DailyVerifyStatisticsV2",
            "EDGetCouponRecord", "ThirdPartyVCode", "TotalVerifyStatisticsV2",
            "UserEDGetCouponRecord", "UserGetCouponRecord", "CouponBeToExpireTimeRecord",
            "PutInCouponManage", "TotalSendCouponStatistics", "CouponDonationInfo",
            "EDGetCouponRecord_Merge", "DailySendCouponStatistics_Merge", "TotalSendCouponStatistics_Merge",
            "DailyVerifyStatisticsV2_Merge", "TotalVerifyStatisticsV2_Merge"
        };

        /// <summary>按名称（忽略大小写）解析出规范表名；未知返回 null。</summary>
        public static string Resolve(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName)) return null;
            foreach (var t in AllTables)
                if (string.Equals(t, tableName, StringComparison.OrdinalIgnoreCase)) return t;
            foreach (var t in MergeTables)
                if (string.Equals(t, tableName, StringComparison.OrdinalIgnoreCase)) return t;
            foreach (var t in RelatedOnlyTables)
                if (string.Equals(t, tableName, StringComparison.OrdinalIgnoreCase)) return t;
            return null;
        }

        public static ITableRefreshProcessor Create(string tableName, string startId, string endId, DatabaseConnections conn,
            MallMergeOptions options)
        {
            switch (tableName)
            {
                // ===== Coupon =====
                case "PutInChannel":
                    return Pure<long, PutInChannelRefreshItem>(tableName, startId, endId,
                        new PutInChannelRefreshRepository(conn.Coupon, conn.DbCoupon));

                case "CardVoucherRule":
                    {
                        var couponRuleRepo = new CouponRuleRefreshRepository(conn.CouponCenter, conn.DbCouponCenter);
                        var related = new CouponRuleRelatedUpdater(couponRuleRepo);
                        return new TableRefreshProcessor<long, CardVoucherRuleRefreshItem>(
                            new CardVoucherRuleRefreshRepository(conn.Coupon, conn.DbCoupon), tableName, startId, endId, related);
                    }

                case "PutInCouponManage":
                    return Pure<long, MallIdLongRefreshItem>(tableName, startId, endId,
                        new PutInCouponManageRefreshRepository(conn.Coupon, conn.DbCoupon));

                // ===== Coupon_Ext =====
                case "CardVoucherInfo":
                    {
                        var lifecycleRepo = new CouponLifeCycleRefreshRepository(conn.CouponExt, conn.DbCouponExt);
                        var related = new CouponLifeCycleRelatedUpdater(lifecycleRepo);
                        return new TableRefreshProcessor<long, CardVoucherInfoRefreshItem>(
                            new CardVoucherInfoRefreshRepository<CardVoucherInfo>(conn.CouponExt, conn.DbCouponExt, conn.Doris,
                                updateConcurrency: options.CardVoucherInfoUpdateConcurrency), tableName, startId, endId, related);
                    }

                // 第五轮（冷表 MallID）：与热表第一轮同逻辑；关联键独立，避免与热表计数混在一起。
                case "CardVoucherInfo_history_MallID":
                    {
                        var lifecycleRepo = new CouponLifeCycleRefreshRepository(conn.CouponExt, conn.DbCouponExt);
                        var related = new CouponLifeCycleRelatedUpdater(lifecycleRepo,
                            checkpointKey: "CouponLifeCycle[rel-history]");
                        return new TableRefreshProcessor<long, CardVoucherInfoRefreshItem>(
                            new CardVoucherInfoRefreshRepository<CardVoucherInfo_history>(conn.CouponExt, conn.DbCouponExt, conn.Doris,
                                updateConcurrency: options.CardVoucherInfoUpdateConcurrency), tableName, startId, endId, related);
                    }

                // 第二轮（冷热表 OperatorMallID）：自身只改 OperatorMallID 相关字段；
                // 同时挂 CouponLifeCycle 关联（仅改 OperatMallID/OperatMallName，检查点键独立，不与其他轮混计数）。
                // Doris 两轮用新检查点键，避免旧版只扫热表的 Done/游标跳过冷表数据。
                case "CardVoucherInfo_OperatorMallID":
                    {
                        var lifecycleRepo = new CouponLifeCycleRefreshRepository(conn.CouponExt, conn.DbCouponExt);
                        var related = new CouponLifeCycleRelatedUpdater(lifecycleRepo,
                            operatOnly: true, checkpointKey: "CouponLifeCycle[rel-op-hot-history]");
                        return new TableRefreshProcessor<long, CardVoucherInfoRefreshItem>(
                            new CardVoucherInfoRefreshRepository<CardVoucherInfo>(conn.CouponExt, conn.DbCouponExt, conn.Doris,
                                CardVoucherInfoMatch.OperatorMallId, options.CardVoucherInfoUpdateConcurrency), tableName, startId, endId, related,
                            checkpointKey: "CardVoucherInfo_OperatorMallID[hot-history]");
                    }

                // 第三轮：冷热表都只改 JoinMallIDList 里的源商场元素，不挂 CouponLifeCycle 关联。
                case "CardVoucherInfo_JoinMallIDList":
                    return new TableRefreshProcessor<long, CardVoucherInfoRefreshItem>(
                        new CardVoucherInfoRefreshRepository<CardVoucherInfo>(conn.CouponExt, conn.DbCouponExt, conn.Doris,
                            CardVoucherInfoMatch.JoinMallIdList, options.CardVoucherInfoUpdateConcurrency), tableName, startId, endId,
                        checkpointKey: "CardVoucherInfo_JoinMallIDList[hot-history]");

                case "CouponAffiliateV2":
                    return Pure<long, MallIdLongRefreshItem>(tableName, startId, endId,
                        new CouponAffiliateV2RefreshRepository(conn.CouponExt, conn.DbCouponExt));

                case "EDGetCouponRecord":
                    return Pure<string, MallIdObjectIdRefreshItem>(tableName, startId, endId,
                        new MallIdOnlyRefreshRepository<EDGetCouponRecord, string, MallIdObjectIdRefreshItem>(
                            conn.CouponExt, conn.DbCouponExt, KeyKind.ObjectIdString, RefreshMode.MallIdIndex));

                case "UserEDGetCouponRecord":
                    return Pure<string, MallIdObjectIdRefreshItem>(tableName, startId, endId,
                        new MallIdOnlyRefreshRepository<UserEDGetCouponRecord, string, MallIdObjectIdRefreshItem>(
                            conn.CouponExt, conn.DbCouponExt, KeyKind.ObjectIdString, RefreshMode.MallIdIndex));

                case "UserGetCouponRecord":
                    // 单表 13.7 亿行，瓶颈是写（磁盘随机 IO，约 12ms/行）：一批 id 分片并发 updateMany
                    // （本表实测 2 路并发吞吐 ≈ 2.2×；片数 = 配置 UserGetCouponRecordUpdateConcurrency，服务端压力大可调小）
                    return Pure<string, MallIdObjectIdRefreshItem>(tableName, startId, endId,
                        new MallIdOnlyRefreshRepository<UserGetCouponRecord, string, MallIdObjectIdRefreshItem>(
                            conn.CouponExt, conn.DbCouponExt, KeyKind.ObjectIdString, RefreshMode.MallIdIndex,
                            options.UserGetCouponRecordUpdateConcurrency));

                case "ThirdPartyVCode":
                    return Pure<string, ThirdPartyVCodeRefreshItem>(tableName, startId, endId,
                        new ThirdPartyVCodeRefreshRepository(conn.CouponExt, conn.DbCouponExt));

                case "DailySendCouponStatistics":
                    return Pure<string, StatisticsRefreshItem>(tableName, startId, endId,
                        new StatisticsRefreshRepository<DailySendCouponStatistics>(conn.CouponExt, conn.DbCouponExt, RefreshMode.MallIdIndex));

                case "TotalSendCouponStatistics":
                    return Pure<string, StatisticsRefreshItem>(tableName, startId, endId,
                        new StatisticsRefreshRepository<TotalSendCouponStatistics>(conn.CouponExt, conn.DbCouponExt, RefreshMode.MallIdIndex));

                case "DailyVerifyStatisticsV2":
                    return Pure<string, StatisticsRefreshItem>(tableName, startId, endId,
                        new StatisticsRefreshRepository<DailyVerifyStatisticsV2>(conn.CouponExt, conn.DbCouponExt, RefreshMode.MallIdIndex));

                case "TotalVerifyStatisticsV2":
                    return Pure<string, StatisticsRefreshItem>(tableName, startId, endId,
                        new StatisticsRefreshRepository<TotalVerifyStatisticsV2>(conn.CouponExt, conn.DbCouponExt, RefreshMode.MallIdIndex));

                // ===== 第四轮：唯一索引冲突合并（删源行，Count 累加到目标行） =====
                case "EDGetCouponRecord_Merge":
                    return Pure<string, CountMergeRefreshItem>(tableName, startId, endId,
                        new CountMergeRefreshRepository<EDGetCouponRecord>(conn.CouponExt, conn.DbCouponExt,
                            CountMergeKeyKind.EDGetCouponRecord));

                case "DailySendCouponStatistics_Merge":
                    return Pure<string, CountMergeRefreshItem>(tableName, startId, endId,
                        new CountMergeRefreshRepository<DailySendCouponStatistics>(conn.CouponExt, conn.DbCouponExt,
                            CountMergeKeyKind.StatisticsOnly));

                case "TotalSendCouponStatistics_Merge":
                    return Pure<string, CountMergeRefreshItem>(tableName, startId, endId,
                        new CountMergeRefreshRepository<TotalSendCouponStatistics>(conn.CouponExt, conn.DbCouponExt,
                            CountMergeKeyKind.StatisticsOnly));

                case "DailyVerifyStatisticsV2_Merge":
                    return Pure<string, CountMergeRefreshItem>(tableName, startId, endId,
                        new CountMergeRefreshRepository<DailyVerifyStatisticsV2>(conn.CouponExt, conn.DbCouponExt,
                            CountMergeKeyKind.VerifyStatisticsOnly));

                case "TotalVerifyStatisticsV2_Merge":
                    return Pure<string, CountMergeRefreshItem>(tableName, startId, endId,
                        new CountMergeRefreshRepository<TotalVerifyStatisticsV2>(conn.CouponExt, conn.DbCouponExt,
                            CountMergeKeyKind.VerifyStatisticsOnly));

                case "CouponExpireTask":
                    return Pure<long, MallIdLongRefreshItem>(tableName, startId, endId,
                        new MallIdOnlyRefreshRepository<CouponExpireTask, long, MallIdLongRefreshItem>(
                            conn.CouponExt, conn.DbCouponExt, KeyKind.Int64, RefreshMode.MallIdIndex));

                case "CouponDonationInfo":
                    return Pure<string, MallIdObjectIdRefreshItem>(tableName, startId, endId,
                        new MallIdOnlyRefreshRepository<CouponDonationInfo, string, MallIdObjectIdRefreshItem>(
                            conn.CouponExt, conn.DbCouponExt, KeyKind.ObjectIdString, RefreshMode.MallIdIndex));

                // ===== CouponCenter =====
                case "CouponBeToExpireTimeRecord":
                    return Pure<string, MallIdObjectIdRefreshItem>(tableName, startId, endId,
                        new MallIdOnlyRefreshRepository<CouponBeToExpireTimeRecord, string, MallIdObjectIdRefreshItem>(
                            conn.CouponCenter, conn.DbCouponCenter, KeyKind.ObjectIdString, RefreshMode.MallIdIndex));

                case "VerificationRule":
                    return Pure<long, VerificationRuleRefreshItem>(tableName, startId, endId,
                        new VerificationRuleRefreshRepository(conn.CouponCenter, conn.DbCouponCenter));

                default:
                    throw new ArgumentException($"未知表名：{tableName}");
            }
        }

        private static ITableRefreshProcessor Pure<TKey, TItem>(string tableName, string startId, string endId,
            IRefreshRepository<TKey, TItem> repo)
            where TItem : class, IRefreshItem<TKey>
        {
            return new TableRefreshProcessor<TKey, TItem>(repo, tableName, startId, endId);
        }
    }
}
