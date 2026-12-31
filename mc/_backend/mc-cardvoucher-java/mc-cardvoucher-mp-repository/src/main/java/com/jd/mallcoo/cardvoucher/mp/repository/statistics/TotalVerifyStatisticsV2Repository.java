package com.jd.mallcoo.cardvoucher.mp.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.TotalVerifyStatisticsV2;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 累计核销统计V2仓储
 * 对应 C#: TotalVerifyStatisticsV2RepositoryAsync (Mc.CardVoucher.MP.Repository.Statistics)
 */
@Repository
public class TotalVerifyStatisticsV2Repository extends ExtCardVoucherBaseRepository<TotalVerifyStatisticsV2, Long> {

    /**
     * 表名
     */
    private static final String TABLE_NAME = "TotalVerifyStatisticsV2";

    @Autowired
    private OperatingLogRepository olra;

    /**
     * 核销统计
     *
     * @param mallId         商场ID
     * @param shopId         商户ID
     * @param cvrId          券模板ID
     * @param statisticsType 统计类别
     * @param statisticCount 统计数量（默认+1）
     * @return 统计结果
     */
    public TotalVerifyStatisticsV2 statistics(long mallId, long shopId, long cvrId, int statisticsType, int statisticCount) {
        TotalVerifyStatisticsV2 tvs = null;

        String only = String.format("%d_%d_%d_%d", mallId, shopId, cvrId, statisticsType);
        QueryWrapper<TotalVerifyStatisticsV2> readQw = new QueryWrapper<>();
        readQw.eq("MallID", mallId)
                .eq("ShopID", shopId)
                .eq("CVRID", cvrId)
                .eq("StatisticsType", statisticsType)
                .eq("Only", only);

        UpdateWrapper<TotalVerifyStatisticsV2> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallId)
                .eq("ShopID", shopId)
                .eq("CVRID", cvrId)
                .eq("StatisticsType", statisticsType)
                .eq("Only", only)
                .setSql("`Count` = `Count` + " + statisticCount)
                .set("UpdateTime", LocalDateTime.now());
        // TODO(mongo-to-mysql): 原MongoDB findOneAndUpdate 使用 upsert=true，MySQL需先查再决定insert或update

        try {
            tvs = findOneAndUpdate(readQw, uw);
        } catch (Exception e) {
            try {
                tvs = findOneAndUpdate(readQw, uw);
            } catch (Exception ex) {
            }
        }

        return tvs;
    }

    /**
     * 刷新重复的核销统计数据
     */
    public void flushRepeat() {
        QueryWrapper<TotalVerifyStatisticsV2> qw = new QueryWrapper<>();
        List<TotalVerifyStatisticsV2> allList = getList(qw);

        var grouped = allList.stream().collect(Collectors.groupingBy(TotalVerifyStatisticsV2::getOnly));

        for (var entry : grouped.entrySet()) {
            var list = entry.getValue();
            if (list.size() <= 1) continue;

            list.sort((a, b) -> Long.compare(b.getCancelCount(), a.getCancelCount()));

            long sumCount = list.stream().mapToLong(TotalVerifyStatisticsV2::getCount).sum();

            TotalVerifyStatisticsV2 first = list.get(0);
            UpdateWrapper<TotalVerifyStatisticsV2> uw = new UpdateWrapper<>();
            uw.eq("_id", first.getId()).eq("Only", first.getOnly())
                    .set("`Count`", sumCount);
            updateOne(uw);

            for (int i = 1; i < list.size(); i++) {
                QueryWrapper<TotalVerifyStatisticsV2> delQw = new QueryWrapper<>();
                delQw.eq("_id", list.get(i).getId());
                delete(delQw);
            }
        }
    }
}
