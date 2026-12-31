package com.jd.mallcoo.service.core.service.statistics;


import com.jd.mallcoo.common.utils.TimeHelper;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.info.OperationMethod;
import com.jd.mallcoo.enums.statistics.StatisticsType;
import com.jd.mallcoo.service.core.repository.statistics.DailySCStatisticsRepository;
import com.jd.mallcoo.service.core.repository.statistics.DailyVerifyStatisticsV2Repository;
import com.jd.mallcoo.service.core.repository.statistics.TotalSCStatisticsRepository;
import com.jd.mallcoo.service.core.repository.statistics.TotalVerifyStatisticsV2Repository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * 统计 service
 */
@Service
public class StatisticsCountService {

    // 服务注入
    /**
     * 每日发券统计 - 仓储
     */
    @Autowired
    private DailySCStatisticsRepository dailySCRepo;

    /**
     * 累计发券统计 - 仓储
     */
    @Autowired
    private TotalSCStatisticsRepository totalSCRepo;

    /**
     * 每日核销统计 - 仓储
     */
    @Autowired
    private DailyVerifyStatisticsV2Repository dailyVerifyRepo;

    /**
     * 累计核销统计 - 仓储
     */
    @Autowired
    private TotalVerifyStatisticsV2Repository totalVerifyRepo;

    /**
     * 商场/商户 发券统计
     *
     * @param mallID         商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @param operaID        操作人ID
     * @param operaName      操作人名称
     * @param sendType       发券方
     * @param platformType   券模块类别
     * @param statisticCount 统计数量（默认+1）
     * @return
     */
    public void sendStatistics(long mallID, long shopID, long cvrID, long operaID, String operaName, OperationMethod sendType,
                               PlatformType platformType, int statisticCount)  {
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

        long createTimeCount = TimeHelper.getDaysNumber();
        if (sendType == OperationMethod.Mall) {    //商场统计
            StatisticsType sType = StatisticsType.Mall;
            // 每日发券统计
            //1. 商场每日发券
            dailySCRepo.statistics(mallID, 0, 0, createTimeCount, operaID, operaName, sType, platformType, statisticCount);
            //2. 商场下的券模板每日发券
            dailySCRepo.statistics(mallID, 0, cvrID, createTimeCount, operaID, operaName, sType, platformType, statisticCount);

            // 累计发券统计（维度与统计方法与每日发券统计完全一致）
            totalSCRepo.statistics(mallID, 0, 0, operaID, operaName, sType, platformType, statisticCount);
            totalSCRepo.statistics(mallID, 0, cvrID, operaID, operaName, sType, platformType, statisticCount);
        } else if (sendType == OperationMethod.Shop && shopID > 0) { //商户统计
            StatisticsType sType = StatisticsType.Shop;
            // 每日发券统计
            //1. 商场下的商户每日发券
            dailySCRepo.statistics(mallID, shopID, 0, createTimeCount, operaID, operaName, sType, platformType, statisticCount);
            //2. 商场下的商户下的券模板每日发券
            dailySCRepo.statistics(mallID, shopID, cvrID, createTimeCount, operaID, operaName, sType, platformType, statisticCount);

            // 累计发券统计（维度与统计方法与每日发券统计完全一致）
            totalSCRepo.statistics(mallID, shopID, 0, operaID, operaName, sType, platformType, statisticCount);
            totalSCRepo.statistics(mallID, shopID, cvrID, operaID, operaName, sType, platformType, statisticCount);
        }
        //总和统计（商场 + 商户）
        StatisticsType sumType = StatisticsType.MallShopSum;
        // 每日发券统计
        dailySCRepo.statistics(mallID, 0, 0, createTimeCount, operaID, operaName, sumType, platformType, statisticCount);
        dailySCRepo.statistics(mallID, 0, cvrID, createTimeCount, operaID, operaName, sumType, platformType, statisticCount);

        // 累计发券统计（维度与统计方法与每日发券统计完全一致）
        totalSCRepo.statistics(mallID, 0, 0, operaID, operaName, sumType, platformType, statisticCount);
        totalSCRepo.statistics(mallID, 0, cvrID, operaID, operaName, sumType, platformType, statisticCount);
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
     * @param platformType   券模块类别
     * @param statisticCount 统计数量（默认+1）
     * @return
     */
    public void verifyStatisticsCount(long mallID, long shopID, long cvrID, long operaID, String operaName, int verifyType,
                                      int platformType, int statisticCount) throws Exception {
        verifyStatistics(mallID, shopID, cvrID, operaID, operaName, verifyType, platformType, 1, statisticCount,null);
    }

    /**
     * 商场/商户 核销券的撤销核销统计
     *
     * @param mallID           核销商场ID
     * @param shopID           商户ID
     * @param cvrID            券模板ID
     * @param operaID          操作人ID
     * @param operaName        操作人名称
     * @param cancelVerifyType 撤销核销方
     * @param platformType     券模块类别
     * @param verifyTime       核销时间（注意是核销时间）
     * @return
     */
    public void verifyStatisticsCancelCount(long mallID, long shopID, long cvrID, long operaID, String operaName, int cancelVerifyType,
                                            int platformType, LocalDateTime verifyTime) throws Exception {
        verifyStatistics(mallID, shopID, cvrID, operaID, operaName, cancelVerifyType, platformType, 2, 1, verifyTime);
    }

    /**
     * 商场/商户 核销/撤销核销 统计
     *
     * @param mallID         核销商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @param operaID        操作人ID
     * @param operaName      操作人名称
     * @param verifyType     核销方
     * @param platformType   券模块类别
     * @param type           统计（1：核销统计，2：撤销核销）
     * @param statisticCount 统计数量（默认+1）
     * @return
     */
    private void verifyStatistics(long mallID, long shopID, long cvrID, long operaID, String operaName, int verifyType,
                                  int platformType, int type, int statisticCount, LocalDateTime time) throws Exception {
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
        if (verifyType == OperationMethod.None.getCode()) {
            return;
        }
        if (time == null) {
            time = LocalDateTime.now();
        }
        long createTimeCount = TimeHelper.getAppointDaysNumber(time);

        //核销
        StatisticsFunction funcDvs = dailyVerifyRepo::statistics;
        TotalStatisticsFunction funcTvs = totalVerifyRepo::statistics;
        if (type == 2) {
            //撤销核销
            funcDvs = dailyVerifyRepo::cancelStatistics;
            funcTvs = totalVerifyRepo::cancelStatistics;
        }
        PlatformType platformTypeEnum=CommonEnum.getEnum(platformType,PlatformType.class);
        if (verifyType == OperationMethod.Mall.getCode()) {  //商场统计
            StatisticsType sType = StatisticsType.Mall;
            // 每日核销统计
            //1. 商场每日 核销/撤销核销
            funcDvs.apply(mallID, 0L, 0L, createTimeCount, operaID, operaName, sType, platformTypeEnum, statisticCount);
            //2. 商场下的券模板每日 核销/撤销核销
            funcDvs.apply(mallID, 0L, cvrID, createTimeCount, operaID, operaName, sType, platformTypeEnum, statisticCount);

            // 累计核销统计（维度与统计方法与每日核销统计完全一致）
            funcTvs.apply(mallID, 0L, 0L, operaID, operaName, sType, platformTypeEnum, statisticCount);
            funcTvs.apply(mallID, 0L, cvrID, operaID, operaName, sType, platformTypeEnum, statisticCount);
        } else if (verifyType == OperationMethod.Shop.getCode() && shopID > 0) {   //商户统计
            StatisticsType sType = StatisticsType.Shop;
            // 每日核销统计
            //1. 商场下的商户每日 核销/撤销核销
            funcDvs.apply(mallID, shopID, 0L, createTimeCount, operaID, operaName, sType, platformTypeEnum, statisticCount);
            //2. 商场下的商户下的券模板每日 核销/撤销核销
            funcDvs.apply(mallID, shopID, cvrID, createTimeCount, operaID, operaName, sType, platformTypeEnum, statisticCount);

            // 累计核销统计（维度与统计方法与每日核销统计完全一致）
            funcTvs.apply(mallID, shopID, 0L, operaID, operaName, sType, platformTypeEnum, statisticCount);
            funcTvs.apply(mallID, shopID, cvrID, operaID, operaName, sType, platformTypeEnum, statisticCount);
        }
        StatisticsType sumType = StatisticsType.MallShopSum;
        // 每日核销统计
        funcDvs.apply(mallID, 0L, 0L, createTimeCount, operaID, operaName, sumType, platformTypeEnum, statisticCount);
        funcDvs.apply(mallID, 0L, cvrID, createTimeCount, operaID, operaName, sumType, platformTypeEnum, statisticCount);

        // 累计核销统计（维度与统计方法与每日核销统计完全一致）
        funcTvs.apply(mallID, 0L, 0L, operaID, operaName, sumType, platformTypeEnum, statisticCount);
        funcTvs.apply(mallID, 0L, cvrID, operaID, operaName, sumType, platformTypeEnum, statisticCount);
    }
}
