package com.jd.mallcoo.cardvoucher.ts.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.TotalVerifyStatisticsV2;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 累计核销统计 - 仓储
 * 对应 C#: TotalVerifyStatisticsV2RepositoryAsync
 */
@Repository
public class TotalVerifyStatisticsV2Repository extends ExtCardVoucherBaseRepository<TotalVerifyStatisticsV2, Long> {

    /**
     * 核销统计
     *
     * @param mallID        商场ID
     * @param shopID        商户ID
     * @param cvrID         券模板ID
     * @param operatingID   操作人ID
     * @param operatingName 操作人名称
     * @param sType         统计类别
     * @param statisticCount 统计数量（默认+1）
     * @return 统计结果
     */
    public TotalVerifyStatisticsV2 statistics(long mallID, long shopID, long cvrID, long operatingID, String operatingName,
                                               int sType, int statisticCount) {
        TotalVerifyStatisticsV2 tvs = null;

        String only = String.format("%d_%d_%d_%d", mallID, shopID, cvrID, sType);
        QueryWrapper<TotalVerifyStatisticsV2> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("ShopID", shopID)
                .eq("CVRID", cvrID)
                .eq("StatisticsType", sType)
                .eq("Only", only);

        UpdateWrapper<TotalVerifyStatisticsV2> uw = new UpdateWrapper<>();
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
