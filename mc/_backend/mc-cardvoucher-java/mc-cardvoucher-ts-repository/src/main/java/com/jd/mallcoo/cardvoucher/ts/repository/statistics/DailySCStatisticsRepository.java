package com.jd.mallcoo.cardvoucher.ts.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.DailySendCouponStatistics;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 发券统计（每日） - 仓储
 * 对应 C#: DailySCStatisticsRepositoryAsync
 */
@Repository
public class DailySCStatisticsRepository extends ExtCardVoucherBaseRepository<DailySendCouponStatistics, Long> {

    /**
     * 统计
     *
     * @param mallID         商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @param createTimeCount 日期的天数
     * @param sType          统计类别
     * @param statisticCount 统计数量（默认+1）
     * @return 统计结果
     */
    public DailySendCouponStatistics statistics(long mallID, long shopID, long cvrID, long createTimeCount,
                                                 int sType, int statisticCount) {
        DailySendCouponStatistics dvs = null;

        String only = String.format("%d_%d_%d_%d_%d", mallID, shopID, cvrID, sType, createTimeCount);
        QueryWrapper<DailySendCouponStatistics> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("ShopID", shopID)
                .eq("CVRID", cvrID)
                .eq("StatisticsType", sType)
                .eq("CreateTimeCount", createTimeCount)
                .eq("Only", only);

        UpdateWrapper<DailySendCouponStatistics> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID)
                .eq("ShopID", shopID)
                .eq("CVRID", cvrID)
                .eq("StatisticsType", sType)
                .eq("CreateTimeCount", createTimeCount)
                .eq("Only", only)
                .setSql("`Count` = `Count` + " + statisticCount)
                .set("CreateTime", LocalDateTime.now());

        try {
            dvs = findOneAndUpdate(qw, uw);
        } catch (Exception e) {
            try {
                dvs = findOneAndUpdate(qw, uw);
            } catch (Exception ex) {
            }
        }

        return dvs;
    }
}
