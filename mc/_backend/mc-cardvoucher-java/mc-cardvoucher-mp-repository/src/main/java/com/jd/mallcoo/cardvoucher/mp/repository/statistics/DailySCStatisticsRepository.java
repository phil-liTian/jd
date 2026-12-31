package com.jd.mallcoo.cardvoucher.mp.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.DailySendCouponStatistics;
import com.jd.mallcoo.cardvoucher.entity.statistics.FlushRepeatModel;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 发券统计（每日）- 仓储
 * 对应 C#: DailySCStatisticsRepositoryAsync
 */
@Repository
public class DailySCStatisticsRepository extends ExtCardVoucherBaseRepository<DailySendCouponStatistics, Long> {

    /**
     * 刷新重复的核销统计数据
     * 对应 C#: FlushRepeat 方法
     */
    public void flushRepeat() {
        // TODO(mongo-to-mysql): MongoDB Aggregation Pipeline 无 MyBatis-Plus Wrapper 等价，需用自定义 Mapper XML + SQL GROUP BY 重写
        // 原逻辑：使用 Aggregation.group("Only").count().as("count") 聚合重复数据
        // 替代方案：全量查询后在内存中分组处理
        QueryWrapper<DailySendCouponStatistics> allQw = new QueryWrapper<>();
        List<DailySendCouponStatistics> allList = getList(allQw);

        if (allList == null || allList.isEmpty()) {
            System.out.println("抱歉，当前未聚合到数据");
            return;
        }

        Map<String, List<DailySendCouponStatistics>> pendingDic = allList.stream()
                .collect(Collectors.groupingBy(DailySendCouponStatistics::getOnly));

        for (Map.Entry<String, List<DailySendCouponStatistics>> entry : pendingDic.entrySet()) {
            String pKey = entry.getKey();
            List<DailySendCouponStatistics> pValues = entry.getValue();

            if (pValues == null || pValues.size() <= 1) {
                continue;
            }

            long sumCount = pValues.stream()
                    .mapToLong(DailySendCouponStatistics::getCount)
                    .sum();

            UpdateWrapper<DailySendCouponStatistics> uw = new UpdateWrapper<>();
            uw.eq("_id", pValues.get(0).getId())
                    .eq("Only", pValues.get(0).getOnly())
                    .set("`Count`", sumCount);
            updateOne(uw);

            for (int i = 1; i < pValues.size(); i++) {
                QueryWrapper<DailySendCouponStatistics> delQw = new QueryWrapper<>();
                delQw.eq("_id", pValues.get(i).getId());
                delete(delQw);
            }
        }
    }
}
