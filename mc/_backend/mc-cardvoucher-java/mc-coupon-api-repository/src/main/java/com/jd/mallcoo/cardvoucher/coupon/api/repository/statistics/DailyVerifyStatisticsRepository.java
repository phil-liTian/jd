package com.jd.mallcoo.cardvoucher.coupon.api.repository.statistics;

import com.jd.mallcoo.cardvoucher.entity.statistics.DailyVerifyStatistics;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 每日核销统计仓储
 * 对应 C#: DailyVerifyStatisticsRepositoryAsync (Mc.Coupon.API.Repository)
 *
 * 注意: C# 版本已标记为废弃(Obsolete)，所有方法被注释掉
 * 请使用 DailyVerifyStatisticsV2Repository 替代
 */
@Repository
@Deprecated
public class DailyVerifyStatisticsRepository extends ExtCardVoucherBaseRepository<DailyVerifyStatistics, String> {
}
