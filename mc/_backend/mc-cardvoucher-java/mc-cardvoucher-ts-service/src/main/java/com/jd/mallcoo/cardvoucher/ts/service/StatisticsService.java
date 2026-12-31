package com.jd.mallcoo.cardvoucher.ts.service;

import com.jd.mallcoo.cardvoucher.enums.Basic.StatisticsType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Info.OperationMethod;
import com.jd.mallcoo.cardvoucher.ts.repository.statistics.DailySCStatisticsRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.statistics.DailyVerifyStatisticsV2Repository;
import com.jd.mallcoo.cardvoucher.ts.repository.statistics.TotalSCStatisticsRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.statistics.TotalVerifyStatisticsV2Repository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * 券统计service
 */
@Service
public class StatisticsService {


    @Autowired
    private DailySCStatisticsRepository dailySCStatisticsRepositoryAsync;

    @Autowired
    private TotalSCStatisticsRepository totalSCStatisticsRepositoryAsync;

    @Autowired
    private DailyVerifyStatisticsV2Repository dailyVerifyStatisticsV2RepositoryAsync;

    @Autowired
    private TotalVerifyStatisticsV2Repository totalVerifyStatisticsV2RepositoryAsync;

    private StatisticsService() {
    }


    /**
     * 商场/商户 发券统计
     *
     * @param mallID         商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @param sendType       发券方
     * @param statisticCount 统计数量（默认+1）
     */
    public void sendStatistics(Long mallID, Long shopID, Long cvrID, OperationMethod sendType, int statisticCount) {
        /*
         * 发券统计说明如下：
         * 统计类别 商场ID      商户ID      券模板ID      统计数量
         * 商场：1. MallID   +       0   +     CVRID   ->       +1
         *       2. MallID   +       0   +         0   ->       +1
         *
         * 商户：1. MallID   +  ShopID   +     CVRID   ->       +1
         *       2. MallID   +  ShopID   +         0   ->       +1
         *
         * 总和：1. MallID   +       0   +     CVRID   ->       +1
         *       2. MallID   +       0   +         0   ->       +1
         * 注：
         * 1.若发券方是商场，则仅记录"商场"和"总和"
         * 2.若发券方是商户，则仅记录"商户"和"总和"
         * 3."商场"和"商户"相互独立，"商户"发券时，不会在"商场"中操作统计数量
         */

        if (sendType == OperationMethod.None) {
            return;
        }

        long createTimeCount = getDaysNumber();
        if (sendType == OperationMethod.Mall) {    // 商场统计
            StatisticsType sType = StatisticsType.Mall;
            // 每日发券统计
            // 1. 商场每日发券
            dailySCStatisticsRepositoryAsync.statistics(mallID, 0L, 0L, createTimeCount, sType.getCode(), statisticCount);
            // 2. 商场下的券模板每日发券
            dailySCStatisticsRepositoryAsync.statistics(mallID, 0L, cvrID, createTimeCount, sType.getCode(), statisticCount);

            // 累计发券统计（维度与统计方法与每日发券统计完全一致）
            totalSCStatisticsRepositoryAsync.statistics(mallID, 0L, 0L, sType.getCode(), statisticCount);
            totalSCStatisticsRepositoryAsync.statistics(mallID, 0L, cvrID, sType.getCode(), statisticCount);
        } else if (sendType == OperationMethod.Shop && shopID > 0) { // 商户统计
            StatisticsType sType = StatisticsType.Shop;
            // 每日发券统计
            // 1. 商场下的商户每日发券
            dailySCStatisticsRepositoryAsync.statistics(mallID, shopID, 0L, createTimeCount, sType.getCode(), statisticCount);
            // 2. 商场下的商户下的券模板每日发券
            dailySCStatisticsRepositoryAsync.statistics(mallID, shopID, cvrID, createTimeCount, sType.getCode(), statisticCount);

            // 累计发券统计（维度与统计方法与每日发券统计完全一致）
            totalSCStatisticsRepositoryAsync.statistics(mallID, shopID, 0L, sType.getCode(), statisticCount);
            totalSCStatisticsRepositoryAsync.statistics(mallID, shopID, cvrID, sType.getCode(), statisticCount);
        }
        // 总和统计（商场 + 商户）
        StatisticsType sumType = StatisticsType.MallShopSum;
        // 每日发券统计
        dailySCStatisticsRepositoryAsync.statistics(mallID, 0L, 0L, createTimeCount, sumType.getCode(), statisticCount);
        dailySCStatisticsRepositoryAsync.statistics(mallID, 0L, cvrID, createTimeCount, sumType.getCode(), statisticCount);

        // 累计发券统计（维度与统计方法与每日发券统计完全一致）
        totalSCStatisticsRepositoryAsync.statistics(mallID, 0L, 0L, sumType.getCode(), statisticCount);
        totalSCStatisticsRepositoryAsync.statistics(mallID, 0L, cvrID, sumType.getCode(), statisticCount);
    }

    /**
     * 商场/商户 发券统计（默认统计数量为1）
     *
     * @param mallID   商场ID
     * @param shopID   商户ID
     * @param cvrID    券模板ID
     * @param sendType 发券方
     */
    public void sendStatistics(Long mallID, Long shopID, Long cvrID, int sendType) {
        sendStatistics(mallID, shopID, cvrID, CommonEnum.getEnum(sendType, OperationMethod.class), 1);
    }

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
    public void verifyStatisticsCount(Long mallID, Long shopID, Long cvrID, Long operaID, String operaName,
                                      OperationMethod verifyType, int statisticCount) {
        verifyStatistics(mallID, shopID, cvrID, operaID, operaName, verifyType, 1, statisticCount, null);
    }

    /**
     * 商场/商户 核销统计（默认统计数量为1）
     *
     * @param mallID     核销商场ID
     * @param shopID     商户ID
     * @param cvrID      券模板ID
     * @param operaID    操作人ID
     * @param operaName  操作人名称
     * @param verifyType 核销方
     */
    public void verifyStatisticsCount(Long mallID, Long shopID, Long cvrID, Long operaID, String operaName,
                                      OperationMethod verifyType) {
        verifyStatisticsCount(mallID, shopID, cvrID, operaID, operaName, verifyType, 1);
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
    private void verifyStatistics(Long mallID, Long shopID, Long cvrID, Long operaID, String operaName,
                                  OperationMethod verifyType, int type, int statisticCount, LocalDateTime time) {
        /*
         * 核销统计说明如下：
         * 统计类别 商场ID      商户ID      券模板ID      统计数量
         * 商场：1. MallID   +       0   +     CVRID   ->       +1
         *       2. MallID   +       0   +         0   ->       +1
         *
         * 商户：1. MallID   +  ShopID   +     CVRID   ->       +1
         *       2. MallID   +  ShopID   +         0   ->       +1
         *
         * 总和：1. MallID   +       0   +     CVRID   ->       +1
         *       2. MallID   +       0   +         0   ->       +1
         * 注：
         * 1.若核销方是商场，则仅记录"商场"和"总和"
         * 2.若核销方是商户，则仅记录"商户"和"总和"
         * 3."商场"和"商户"相互独立，"商户"核销时，不会在"商场"中操作统计数量
         */
        if (verifyType == OperationMethod.None) {
            return;
        }
        if (time == null) {
            time = LocalDateTime.now();
        }
        long createTimeCount = getAppointDaysNumber(time);

        if (verifyType == OperationMethod.Mall) {  // 商场统计
            StatisticsType sType = StatisticsType.Mall;
            // 每日核销统计
            // 1. 商场每日 核销/撤销核销
            dailyVerifyStatisticsV2RepositoryAsync.statistics(mallID, 0L, 0L, createTimeCount, operaID, operaName, sType.getCode(), statisticCount);
            // 2. 商场下的券模板每日 核销/撤销核销
            dailyVerifyStatisticsV2RepositoryAsync.statistics(mallID, 0L, cvrID, createTimeCount, operaID, operaName, sType.getCode(), statisticCount);

            // 累计核销统计（维度与统计方法与每日核销统计完全一致）
            totalVerifyStatisticsV2RepositoryAsync.statistics(mallID, 0L, 0L, operaID, operaName, sType.getCode(), statisticCount);
            totalVerifyStatisticsV2RepositoryAsync.statistics(mallID, 0L, cvrID, operaID, operaName, sType.getCode(), statisticCount);
        } else if (verifyType == OperationMethod.Shop && shopID > 0) {   // 商户统计
            StatisticsType sType = StatisticsType.Shop;
            // 每日核销统计
            // 1. 商场下的商户每日 核销/撤销核销
            dailyVerifyStatisticsV2RepositoryAsync.statistics(mallID, shopID, 0L, createTimeCount, operaID, operaName, sType.getCode(), statisticCount);
            // 2. 商场下的商户下的券模板每日 核销/撤销核销
            dailyVerifyStatisticsV2RepositoryAsync.statistics(mallID, shopID, cvrID, createTimeCount, operaID, operaName, sType.getCode(), statisticCount);

            // 累计核销统计（维度与统计方法与每日核销统计完全一致）
            totalVerifyStatisticsV2RepositoryAsync.statistics(mallID, shopID, 0L, operaID, operaName, sType.getCode(), statisticCount);
            totalVerifyStatisticsV2RepositoryAsync.statistics(mallID, shopID, cvrID, operaID, operaName, sType.getCode(), statisticCount);
        }
        StatisticsType sumType = StatisticsType.MallShopSum;
        // 每日核销统计
        dailyVerifyStatisticsV2RepositoryAsync.statistics(mallID, 0L, 0L, createTimeCount, operaID, operaName, sumType.getCode(), statisticCount);
        dailyVerifyStatisticsV2RepositoryAsync.statistics(mallID, 0L, cvrID, createTimeCount, operaID, operaName, sumType.getCode(), statisticCount);

        // 累计核销统计（维度与统计方法与每日核销统计完全一致）
        totalVerifyStatisticsV2RepositoryAsync.statistics(mallID, 0L, 0L, operaID, operaName, sumType.getCode(), statisticCount);
        totalVerifyStatisticsV2RepositoryAsync.statistics(mallID, 0L, cvrID, operaID, operaName, sumType.getCode(), statisticCount);
    }

    /**
     * 获取天数编号
     *
     * @return 天数编号
     */
    private long getDaysNumber() {
        // 简化实现，实际需要从工具类获取
        return LocalDateTime.now().toLocalDate().toEpochDay();
    }

    /**
     * 获取指定时间的天数编号
     *
     * @param time 时间
     * @return 天数编号
     */
    private long getAppointDaysNumber(LocalDateTime time) {
        // 简化实现，实际需要从工具类获取
        return time.toLocalDate().toEpochDay();
    }
}
