package com.jd.mallcoo.cardvoucher.coupon.api.service.statistics;

import com.jd.mallcoo.cardvoucher.coupon.api.repository.statistics.DailyVerifyStatisticsV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.statistics.TotalVerifyStatisticsV2Repository;
import com.jd.mallcoo.cardvoucher.enums.Basic.StatisticsType;
import com.jd.mallcoo.cardvoucher.enums.Info.OperationMethod;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * 统计服务（新）
 * 对应 C#: Mc.Coupon.API.Service.Statistics.StatisticsService
 */
@Slf4j
@Service
public class StatisticsService {

    @Autowired
    private DailyVerifyStatisticsV2Repository dailyVerifyStatisticsV2Repository;

    @Autowired
    private TotalVerifyStatisticsV2Repository totalVerifyStatisticsV2Repository;

    /**
     * 商场/商户 核销统计
     *
     * @param mallID         核销商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @param operaID        操作人ID
     * @param operaName      操作人名称
     * @param verifyType     核销方
     * @param statisticCount 统计数量（默认+1）
     */
    public void verifyStatisticsCount(long mallID, long shopID, long cvrID, long operaID, String operaName,
                                      OperationMethod verifyType, int statisticCount) {
        verifyStatistics(mallID, shopID, cvrID, operaID, operaName, verifyType, 1, statisticCount, null);
    }

    /**
     * 商场/商户 撤销核销统计
     *
     * @param mallID           核销商场ID
     * @param shopID           商户ID
     * @param cvrID            券模板ID
     * @param operaID          操作人ID
     * @param operaName        操作人名称
     * @param cancelVerifyType 撤销核销方
     * @param verifyTime       核销时间
     */
    public void verifyStatisticsCancelCount(long mallID, long shopID, long cvrID, long operaID, String operaName,
            OperationMethod cancelVerifyType, LocalDateTime verifyTime) {
        verifyStatistics(mallID, shopID, cvrID, operaID, operaName, cancelVerifyType, 2, 1, verifyTime);
    }

    /**
     * 商场/商户 核销/撤销核销 统计
     *
     * @param mallID         核销/撤销核销 商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @param operaID        操作人ID
     * @param operaName      操作人名称
     * @param verifyType     核销方
     * @param type           统计（1：核销统计，2：撤销核销）
     * @param statisticCount 统计数量（默认+1）
     * @param time           时间
     */
    private void verifyStatistics(long mallID, long shopID, long cvrID, long operaID, String operaName,
            OperationMethod verifyType, int type, int statisticCount, LocalDateTime time) {
        
        if (verifyType == OperationMethod.None) {
            return;
        }

        if (time == null) {
            time = LocalDateTime.now();
        }

        long createTimeCount = getAppointDaysNumber(time);

        if (type == 1) {
            // 核销
            if (verifyType == OperationMethod.Mall) {
                StatisticsType sType = StatisticsType.Mall;
                // 每日核销统计
                dailyVerifyStatisticsV2Repository.statistics(mallID, 0, 0, createTimeCount, operaID, operaName, sType, statisticCount);
                dailyVerifyStatisticsV2Repository.statistics(mallID, 0, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
                // 累计核销统计
                totalVerifyStatisticsV2Repository.statistics(mallID, 0, 0, operaID, operaName, sType, statisticCount);
                totalVerifyStatisticsV2Repository.statistics(mallID, 0, cvrID, operaID, operaName, sType, statisticCount);
            } else if (verifyType == OperationMethod.Shop && shopID > 0) {
                StatisticsType sType = StatisticsType.Shop;
                // 每日核销统计
                dailyVerifyStatisticsV2Repository.statistics(mallID, shopID, 0, createTimeCount, operaID, operaName, sType, statisticCount);
                dailyVerifyStatisticsV2Repository.statistics(mallID, shopID, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
                // 累计核销统计
                totalVerifyStatisticsV2Repository.statistics(mallID, shopID, 0, operaID, operaName, sType, statisticCount);
                totalVerifyStatisticsV2Repository.statistics(mallID, shopID, cvrID, operaID, operaName, sType, statisticCount);
            }

            StatisticsType sumType = StatisticsType.MallShopSum;
            // 每日核销统计
            dailyVerifyStatisticsV2Repository.statistics(mallID, 0, 0, createTimeCount, operaID, operaName, sumType, statisticCount);
            dailyVerifyStatisticsV2Repository.statistics(mallID, 0, cvrID, createTimeCount, operaID, operaName, sumType, statisticCount);
            // 累计核销统计
            totalVerifyStatisticsV2Repository.statistics(mallID, 0, 0, operaID, operaName, sumType, statisticCount);
            totalVerifyStatisticsV2Repository.statistics(mallID, 0, cvrID, operaID, operaName, sumType, statisticCount);
        } else {
            // 撤销核销
            if (verifyType == OperationMethod.Mall) {
                StatisticsType sType = StatisticsType.Mall;
                // 每日撤销核销统计
                dailyVerifyStatisticsV2Repository.cancelStatistics(mallID, 0, 0, createTimeCount, operaID, operaName, sType, statisticCount);
                dailyVerifyStatisticsV2Repository.cancelStatistics(mallID, 0, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
                // 累计撤销核销统计
                totalVerifyStatisticsV2Repository.cancelStatistics(mallID, 0, 0, operaID, operaName, sType, statisticCount);
                totalVerifyStatisticsV2Repository.cancelStatistics(mallID, 0, cvrID, operaID, operaName, sType, statisticCount);
            } else if (verifyType == OperationMethod.Shop && shopID > 0) {
                StatisticsType sType = StatisticsType.Shop;
                // 每日撤销核销统计
                dailyVerifyStatisticsV2Repository.cancelStatistics(mallID, shopID, 0, createTimeCount, operaID, operaName, sType, statisticCount);
                dailyVerifyStatisticsV2Repository.cancelStatistics(mallID, shopID, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
                // 累计撤销核销统计
                totalVerifyStatisticsV2Repository.cancelStatistics(mallID, shopID, 0, operaID, operaName, sType, statisticCount);
                totalVerifyStatisticsV2Repository.cancelStatistics(mallID, shopID, cvrID, operaID, operaName, sType, statisticCount);
            }

            StatisticsType sumType = StatisticsType.MallShopSum;
            // 每日撤销核销统计
            dailyVerifyStatisticsV2Repository.cancelStatistics(mallID, 0, 0, createTimeCount, operaID, operaName, sumType, statisticCount);
            dailyVerifyStatisticsV2Repository.cancelStatistics(mallID, 0, cvrID, createTimeCount, operaID, operaName, sumType, statisticCount);
            // 累计撤销核销统计
            totalVerifyStatisticsV2Repository.cancelStatistics(mallID, 0, 0, operaID, operaName, sumType, statisticCount);
            totalVerifyStatisticsV2Repository.cancelStatistics(mallID, 0, cvrID, operaID, operaName, sumType, statisticCount);
        }
    }

    /**
     * 获取指定日期的时间计数
     */
    private long getAppointDaysNumber(LocalDateTime time) {
        // 简化实现：返回从1970-01-01到指定日期的天数
        return time.toLocalDate().toEpochDay();
    }
}
