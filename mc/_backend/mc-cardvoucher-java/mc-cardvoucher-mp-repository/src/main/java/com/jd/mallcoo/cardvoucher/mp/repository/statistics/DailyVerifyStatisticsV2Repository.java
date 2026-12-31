package com.jd.mallcoo.cardvoucher.mp.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.DailyVerifyStatisticsV2;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 每日核销统计V2仓储
 * 对应 C#: DailyVerifyStatisticsV2RepositoryAsync (Mc.CardVoucher.MP.Repository.Statistics)
 */
@Repository
public class DailyVerifyStatisticsV2Repository extends ExtCardVoucherBaseRepository<DailyVerifyStatisticsV2, Long> {

    /**
     * 表名
     */
    private static final String TABLE_NAME = "DailyVerifyStatisticsV2";

    @Autowired
    private OperatingLogRepository olra;

    /**
     * 核销统计
     *
     * @param mallId         商场ID
     * @param shopId         商户ID
     * @param cvrId          券模板ID
     * @param createTimeCount 日期的天数
     * @param statisticsType 统计类别
     * @param statisticCount 统计数量（默认+1）
     * @param createTime     创建时间（刷数据用）
     * @return 统计结果
     */
    public DailyVerifyStatisticsV2 statistics(long mallId, long shopId, long cvrId, long createTimeCount,
                                             int statisticsType, int statisticCount, LocalDateTime createTime) {
        DailyVerifyStatisticsV2 dvs = null;

        if (createTime == null) {
            createTime = LocalDateTime.now();
        }

        String only = String.format("%d_%d_%d_%d_%d", mallId, shopId, cvrId, statisticsType, createTimeCount);
        QueryWrapper<DailyVerifyStatisticsV2> readQw = new QueryWrapper<>();
        readQw.eq("MallID", mallId)
                .eq("ShopID", shopId)
                .eq("CVRID", cvrId)
                .eq("StatisticsType", statisticsType)
                .eq("CreateTimeCount", createTimeCount)
                .eq("Only", only);

        UpdateWrapper<DailyVerifyStatisticsV2> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallId)
                .eq("ShopID", shopId)
                .eq("CVRID", cvrId)
                .eq("StatisticsType", statisticsType)
                .eq("CreateTimeCount", createTimeCount)
                .eq("Only", only)
                .setSql("`Count` = `Count` + " + statisticCount)
                .set("CreateTime", createTime);
        // TODO(mongo-to-mysql): 原MongoDB findOneAndUpdate 使用 upsert=true，MySQL需先查再决定insert或update

        try {
            dvs = findOneAndUpdate(readQw, uw);
        } catch (Exception e) {
            try {
                dvs = findOneAndUpdate(readQw, uw);
            } catch (Exception ex) {
            }
        }

        return dvs;
    }

    /**
     * 刷新重复的核销统计数据
     */
    public void flushRepeat() {
        QueryWrapper<DailyVerifyStatisticsV2> qw = new QueryWrapper<>();
        List<DailyVerifyStatisticsV2> allList = getList(qw);

        var grouped = allList.stream().collect(Collectors.groupingBy(DailyVerifyStatisticsV2::getOnly));

        for (var entry : grouped.entrySet()) {
            var list = entry.getValue();
            if (list.size() <= 1) continue;

            list.sort((a, b) -> Long.compare(b.getCancelCount(), a.getCancelCount()));

            long sumCount = list.stream().mapToLong(DailyVerifyStatisticsV2::getCount).sum();

            DailyVerifyStatisticsV2 first = list.get(0);
            UpdateWrapper<DailyVerifyStatisticsV2> uw = new UpdateWrapper<>();
            uw.eq("_id", first.getId()).eq("Only", first.getOnly())
                    .set("`Count`", sumCount);
            updateOne(uw);

            for (int i = 1; i < list.size(); i++) {
                QueryWrapper<DailyVerifyStatisticsV2> delQw = new QueryWrapper<>();
                delQw.eq("_id", list.get(i).getId());
                delete(delQw);
            }
        }
    }
}
