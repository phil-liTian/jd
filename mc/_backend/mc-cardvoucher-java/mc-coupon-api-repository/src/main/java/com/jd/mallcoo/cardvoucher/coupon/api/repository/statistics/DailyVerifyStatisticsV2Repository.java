package com.jd.mallcoo.cardvoucher.coupon.api.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.DailyVerifyStatisticsV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.StatisticsType;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 每日核销统计仓储
 * 对应 C#: DailyVerifyStatisticsV2RepositoryAsync (Mc.Coupon.API.Repository.Statistics)
 */
@Repository
public class DailyVerifyStatisticsV2Repository extends ExtCardVoucherBaseRepository<DailyVerifyStatisticsV2, Long> {

    /**
     * 核销统计
     */
    public DailyVerifyStatisticsV2 statistics(long mallID, long shopID, long cvrID, long createTimeCount, long operatingID,
            String operatingName, StatisticsType sType, int statisticCount) {

        String only = String.format("%d_%d_%d_%d_%d", mallID, shopID, cvrID, sType.getCode(), createTimeCount);

        QueryWrapper<DailyVerifyStatisticsV2> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
          .eq("ShopID", shopID)
          .eq("CVRID", cvrID)
          .eq("StatisticsType", sType.getCode())
          .eq("CreateTimeCount", createTimeCount)
          .eq("Only", only);

        UpdateWrapper<DailyVerifyStatisticsV2> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID)
          .eq("ShopID", shopID)
          .eq("CVRID", cvrID)
          .eq("StatisticsType", sType.getCode())
          .eq("CreateTimeCount", createTimeCount)
          .eq("Only", only)
          .setSql("`Count` = `Count` + " + statisticCount)
          .set("CreateTime", LocalDateTime.now());

        DailyVerifyStatisticsV2 dvs = null;
        try {
            // TODO: 原MongoDB upsert=true, 需确认MySQL中是否需INSERT ON DUPLICATE KEY UPDATE逻辑
            dvs = findOneAndUpdate(qw, uw);
        } catch (Exception e) {
            try {
                dvs = findOneAndUpdate(qw, uw);
            } catch (Exception ex) {
                // 忽略异常
            }
        }

        return dvs;
    }

    /**
     * 撤销核销统计
     */
    public DailyVerifyStatisticsV2 cancelStatistics(long mallID, long shopID, long cvrID, long createTimeCount, long operatingID,
            String operatingName, StatisticsType sType, int statisticCount) {

        QueryWrapper<DailyVerifyStatisticsV2> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
          .eq("ShopID", shopID)
          .eq("CVRID", cvrID)
          .eq("StatisticsType", sType.getCode())
          .eq("CreateTimeCount", createTimeCount);

        UpdateWrapper<DailyVerifyStatisticsV2> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID)
          .eq("ShopID", shopID)
          .eq("CVRID", cvrID)
          .eq("StatisticsType", sType.getCode())
          .eq("CreateTimeCount", createTimeCount)
          .setSql("CancelCount = CancelCount + 1");

        DailyVerifyStatisticsV2 dvs = null;
        try {
            dvs = findOneAndUpdate(qw, uw);
        } catch (Exception e) {
            return null;
        }
        return dvs;
    }
}