package com.jd.mallcoo.cardvoucher.coupon.api.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.TotalSendCouponStatistics;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 发券统计（累计）仓储
 * 对应 C#: TotalSCStatisticsRepositoryAsync (Mc.Coupon.API.Repository.Statistics)
 */
@Repository
public class TotalSCStatisticsRepository extends ExtCardVoucherBaseRepository<TotalSendCouponStatistics, Long> {

    /**
     * 新增统计记录
     */
    public void add(TotalSendCouponStatistics entity) {
        insert(entity);
    }

    /**
     * 刷新重复的统计数据
     * TODO: 原MongoDB Aggregation管道，MySQL中改用 GROUP BY + HAVING COUNT > 1
     */
    public void flushRepeat() {
        QueryWrapper<TotalSendCouponStatistics> qwAll = new QueryWrapper<>();
        qwAll.select("Only")
          .groupBy("Only")
          .having("COUNT(*) > 1");
        List<TotalSendCouponStatistics> duplicateOnlyList = getList(qwAll);

        if (duplicateOnlyList == null || duplicateOnlyList.isEmpty()) {
            System.out.println("恭喜，当前没有聚合到重复数据");
            return;
        }

        System.out.println(String.format("共有\"%s\"条重复数据需要处理", duplicateOnlyList.size()));

        List<String> onlyList = duplicateOnlyList.stream()
                .map(TotalSendCouponStatistics::getOnly)
                .collect(Collectors.toList());

        QueryWrapper<TotalSendCouponStatistics> pendingQw = new QueryWrapper<>();
        pendingQw.in("Only", onlyList);
        List<TotalSendCouponStatistics> pendingList = getList(pendingQw);

        if (pendingList == null || pendingList.isEmpty()) {
            System.out.println("抱歉，根据重复Only没有获取到对应的统计数据");
            return;
        }

        Map<String, List<TotalSendCouponStatistics>> pendingDic = pendingList.stream()
                .collect(Collectors.groupingBy(TotalSendCouponStatistics::getOnly));

        for (Map.Entry<String, List<TotalSendCouponStatistics>> entry : pendingDic.entrySet()) {
            String pKey = entry.getKey();
            List<TotalSendCouponStatistics> pValues = entry.getValue();

            if (pValues == null || pValues.size() <= 1) { continue; }

            long sumCount = pValues.stream().mapToLong(TotalSendCouponStatistics::getCount).sum();

            // 更新第一条
            UpdateWrapper<TotalSendCouponStatistics> uw = new UpdateWrapper<>();
            uw.eq("id", pValues.get(0).getId())
              .eq("Only", pValues.get(0).getOnly())
              .set("`Count`", sumCount);
            updateOne(uw);

            // 删除第二条及以后的重复数据
            for (int i = 1; i < pValues.size(); i++) {
                QueryWrapper<TotalSendCouponStatistics> delQw = new QueryWrapper<>();
                delQw.eq("id", pValues.get(i).getId());
                delete(delQw);
            }
        }
    }
}