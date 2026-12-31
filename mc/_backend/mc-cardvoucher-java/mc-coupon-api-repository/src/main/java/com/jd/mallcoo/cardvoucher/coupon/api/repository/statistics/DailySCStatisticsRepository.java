package com.jd.mallcoo.cardvoucher.coupon.api.repository.statistics;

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
 * 发券统计（每日）仓储
 * 对应 C#: DailySCStatisticsRepositoryAsync (Mc.Coupon.API.Repository.Statistics)
 */
@Repository
public class DailySCStatisticsRepository extends ExtCardVoucherBaseRepository<DailySendCouponStatistics, Long> {

    /**
     * 刷新重复的核销统计数据
     * 对应 C#: FlushRepeat 方法
     * TODO: 原MongoDB Aggregation管道，MySQL中改用 GROUP BY + HAVING COUNT > 1 查询
     */
    public void flushRepeat() {
        // TODO: 原MongoDB aggregation pipeline, 需改用SQL: SELECT Only, COUNT(*) as cnt FROM DailySendCouponStatistics GROUP BY Only HAVING cnt > 1
        // 此处用MyBatis-Plus模拟基础逻辑
        QueryWrapper<DailySendCouponStatistics> qwAll = new QueryWrapper<>();
        qwAll.select("Only")
          .groupBy("Only")
          .having("COUNT(*) > 1");
        List<DailySendCouponStatistics> duplicateOnlyList = getList(qwAll);

        if (duplicateOnlyList == null || duplicateOnlyList.isEmpty()) {
            System.out.println("恭喜，当前没有聚合到重复数据");
            return;
        }

        System.out.println(String.format("共有\"%s\"条重复数据需要处理", duplicateOnlyList.size()));

        List<String> onlyList = duplicateOnlyList.stream()
                .map(DailySendCouponStatistics::getOnly)
                .collect(Collectors.toList());

        QueryWrapper<DailySendCouponStatistics> pendingQw = new QueryWrapper<>();
        pendingQw.in("Only", onlyList);
        List<DailySendCouponStatistics> pendingList = getList(pendingQw);

        if (pendingList == null || pendingList.isEmpty()) {
            System.out.println("抱歉，根据重复Only没有取到对应的统计数据");
            return;
        }

        Map<String, List<DailySendCouponStatistics>> pendingDic = pendingList.stream()
                .collect(Collectors.groupingBy(DailySendCouponStatistics::getOnly));

        for (Map.Entry<String, List<DailySendCouponStatistics>> entry : pendingDic.entrySet()) {
            String pKey = entry.getKey();
            List<DailySendCouponStatistics> pValues = entry.getValue();

            if (pValues == null || pValues.size() <= 1) { continue; }

            long sumCount = pValues.stream().mapToLong(DailySendCouponStatistics::getCount).sum();

            // 更新第一条
            UpdateWrapper<DailySendCouponStatistics> uw = new UpdateWrapper<>();
            uw.eq("id", pValues.get(0).getId())
              .eq("Only", pValues.get(0).getOnly())
              .set("`Count`", sumCount);
            updateOne(uw);

            // 删除第二条及以后的重复数据
            for (int i = 1; i < pValues.size(); i++) {
                QueryWrapper<DailySendCouponStatistics> delQw = new QueryWrapper<>();
                delQw.eq("id", pValues.get(i).getId());
                delete(delQw);
            }
        }
    }
}