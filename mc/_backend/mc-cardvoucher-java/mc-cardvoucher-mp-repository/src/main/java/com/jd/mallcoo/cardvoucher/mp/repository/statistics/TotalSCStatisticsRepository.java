package com.jd.mallcoo.cardvoucher.mp.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.FlushRepeatModel;
import com.jd.mallcoo.cardvoucher.entity.statistics.TotalSendCouponStatistics;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 发券统计（累计）- 仓储
 * 对应 C#: TotalSCStatisticsRepositoryAsync
 */
@Repository
public class TotalSCStatisticsRepository extends ExtCardVoucherBaseRepository<TotalSendCouponStatistics, Long> {

    /**
     * 刷新重复的核销统计数据
     * 对应 C#: FlushRepeat 方法
     */
    public void flushRepeat() {
        // TODO(mongo-to-mysql): MongoDB Aggregation Pipeline 无 MyBatis-Plus Wrapper 等价，需用自定义 Mapper XML + SQL GROUP BY 重写
        // 原逻辑：使用 Aggregation.group("Only").count().as("count") 聚合重复数据
        // 替代方案：全量查询后在内存中分组处理
        QueryWrapper<TotalSendCouponStatistics> allQw = new QueryWrapper<>();
        List<TotalSendCouponStatistics> allList = getList(allQw);

        if (allList == null || allList.isEmpty()) {
            System.out.println("抱歉，当前未聚合到数据");
            return;
        }

        Map<String, List<TotalSendCouponStatistics>> pendingDic = allList.stream()
                .collect(Collectors.groupingBy(TotalSendCouponStatistics::getOnly));

        for (Map.Entry<String, List<TotalSendCouponStatistics>> entry : pendingDic.entrySet()) {
            String pKey = entry.getKey();
            List<TotalSendCouponStatistics> pValues = entry.getValue();

            if (pValues == null || pValues.size() <= 1) {
                continue;
            }

            long sumCount = pValues.stream()
                    .mapToLong(TotalSendCouponStatistics::getCount)
                    .sum();

            UpdateWrapper<TotalSendCouponStatistics> uw = new UpdateWrapper<>();
            uw.eq("_id", pValues.get(0).getId())
                    .eq("Only", pValues.get(0).getOnly())
                    .set("`Count`", sumCount);
            updateOne(uw);

            for (int i = 1; i < pValues.size(); i++) {
                QueryWrapper<TotalSendCouponStatistics> delQw = new QueryWrapper<>();
                delQw.eq("_id", pValues.get(i).getId());
                delete(delQw);
            }
        }
    }
}
