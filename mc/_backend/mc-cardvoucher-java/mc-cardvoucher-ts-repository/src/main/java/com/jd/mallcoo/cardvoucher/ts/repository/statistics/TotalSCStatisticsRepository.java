package com.jd.mallcoo.cardvoucher.ts.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.TotalSendCouponStatistics;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 发券统计（累计） - 仓储
 * 对应 C#: TotalSCStatisticsRepositoryAsync
 */
@Repository
public class TotalSCStatisticsRepository extends ExtCardVoucherBaseRepository<TotalSendCouponStatistics, Long> {

    /**
     * 统计
     *
     * @param mallID         商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @param sType          统计类别
     * @param statisticCount 统计数量（默认+1）
     * @return 统计结果
     */
    public TotalSendCouponStatistics statistics(long mallID, long shopID, long cvrID, int sType, int statisticCount) {
        TotalSendCouponStatistics tvs = null;

        String only = String.format("%d_%d_%d_%d", mallID, shopID, cvrID, sType);
        QueryWrapper<TotalSendCouponStatistics> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("ShopID", shopID)
                .eq("CVRID", cvrID)
                .eq("StatisticsType", sType)
                .eq("Only", only);

        UpdateWrapper<TotalSendCouponStatistics> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID)
                .eq("ShopID", shopID)
                .eq("CVRID", cvrID)
                .eq("StatisticsType", sType)
                .eq("Only", only)
                .setSql("`Count` = `Count` + " + statisticCount)
                .set("UpdateTime", LocalDateTime.now());

        try {
            tvs = findOneAndUpdate(qw, uw);
        } catch (Exception e) {
            try {
                tvs = findOneAndUpdate(qw, uw);
            } catch (Exception ex) {
            }
        }

        return tvs;
    }
}
