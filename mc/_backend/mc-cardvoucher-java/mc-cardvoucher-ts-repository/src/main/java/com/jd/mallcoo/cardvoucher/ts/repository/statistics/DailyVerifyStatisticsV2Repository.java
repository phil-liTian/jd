package com.jd.mallcoo.cardvoucher.ts.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.DailyVerifyStatisticsV2;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 每日核销统计 - 仓储
 * 对应 C#: DailyVerifyStatisticsV2RepositoryAsync
 */
@Repository
public class DailyVerifyStatisticsV2Repository extends ExtCardVoucherBaseRepository<DailyVerifyStatisticsV2, Long> {

    /**
     * 核销统计
     *
     * @param mallID          商场ID
     * @param shopID          商户ID
     * @param cvrID           券模板ID
     * @param createTimeCount 日期的天数
     * @param operatingID     操作人ID
     * @param operatingName   操作人名称
     * @param sType           统计类别
     * @param statisticCount  统计数量（默认+1）
     * @return 统计结果
     */
    public DailyVerifyStatisticsV2 statistics(long mallID, long shopID, long cvrID, long createTimeCount, long operatingID,
                                               String operatingName, int sType, int statisticCount) {
        DailyVerifyStatisticsV2 dvs = null;

        String only = String.format("%d_%d_%d_%d_%d", mallID, shopID, cvrID, sType, createTimeCount);
        QueryWrapper<DailyVerifyStatisticsV2> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("ShopID", shopID)
                .eq("CVRID", cvrID)
                .eq("StatisticsType", sType)
                .eq("CreateTimeCount", createTimeCount)
                .eq("Only", only);

        UpdateWrapper<DailyVerifyStatisticsV2> uw = new UpdateWrapper<>();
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
