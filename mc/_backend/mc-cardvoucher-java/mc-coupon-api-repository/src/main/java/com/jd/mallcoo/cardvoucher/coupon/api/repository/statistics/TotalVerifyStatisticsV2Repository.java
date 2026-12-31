package com.jd.mallcoo.cardvoucher.coupon.api.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.TotalVerifyStatisticsV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.StatisticsType;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 累计核销统计仓储
 * 对应 C#: TotalVerifyStatisticsV2RepositoryAsync (Mc.Coupon.API.Repository.Statistics)
 */
@Repository
public class TotalVerifyStatisticsV2Repository extends ExtCardVoucherBaseRepository<TotalVerifyStatisticsV2, Long> {

    /**
     * 核销统计
     */
    public TotalVerifyStatisticsV2 statistics(long mallID, long shopID, long cvrID, long operatingID,
            String operatingName, StatisticsType sType, int statisticCount) {

        String only = String.format("%d_%d_%d_%d", mallID, shopID, cvrID, sType.getCode());

        QueryWrapper<TotalVerifyStatisticsV2> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
          .eq("ShopID", shopID)
          .eq("CVRID", cvrID)
          .eq("StatisticsType", sType.getCode())
          .eq("Only", only);

        UpdateWrapper<TotalVerifyStatisticsV2> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID)
          .eq("ShopID", shopID)
          .eq("CVRID", cvrID)
          .eq("StatisticsType", sType.getCode())
          .eq("Only", only)
          .setSql("`Count` = `Count` + " + statisticCount)
          .set("UpdateTime", LocalDateTime.now());

        TotalVerifyStatisticsV2 tvs = null;
        try {
            // TODO: 原MongoDB upsert=true, 需确认MySQL中是否需INSERT ON DUPLICATE KEY UPDATE逻辑
            tvs = findOneAndUpdate(qw, uw);
        } catch (Exception e) {
            try {
                tvs = findOneAndUpdate(qw, uw);
            } catch (Exception ex) {
                // 忽略异常
            }
        }
        return tvs;
    }

    /**
     * 撤销核销统计
     */
    public TotalVerifyStatisticsV2 cancelStatistics(long mallID, long shopID, long cvrID, long operatingID,
            String operatingName, StatisticsType sType, int statisticCount) {

        QueryWrapper<TotalVerifyStatisticsV2> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
          .eq("ShopID", shopID)
          .eq("CVRID", cvrID)
          .eq("StatisticsType", sType.getCode());

        UpdateWrapper<TotalVerifyStatisticsV2> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID)
          .eq("ShopID", shopID)
          .eq("CVRID", cvrID)
          .eq("StatisticsType", sType.getCode())
          .setSql("CancelCount = CancelCount + " + statisticCount);

        TotalVerifyStatisticsV2 tvs;
        try {
            tvs = findOneAndUpdate(qw, uw);
        } catch (Exception e) {
            return null;
        }
        return tvs;
    }
}