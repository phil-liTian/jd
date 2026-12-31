package com.jd.mallcoo.tuan.task.core.repository.redis;

import com.jd.mallcoo.tuan.common.cache.RedisService;
import com.jd.mallcoo.tuan.common.enums.BuyLimitType;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.time.temporal.WeekFields;
import java.util.Locale;

@Component
public class UserBuyCountRepository {

    private static final String HASH_NAME = "tuan_buycount_";
    private static final String HASH_CIRCLE_NAME = "buycount:circle:tuanId_";

    @Autowired
    private RedisService redisService;

    public int decreBuyCount(long tuanId, long userId, int buyCount) {
        Long count = redisService.hashDecrement(HASH_NAME + tuanId, String.valueOf(userId), buyCount);
        return count.intValue();
    }

    /**
     * 减少团购购买次数
     */
    public int decreTuanBuyCount(long tuanId, long userId, int buyCount, BuyLimitType buyLimitType, LocalDateTime createTime) {

        String hashName = HASH_CIRCLE_NAME + tuanId;
        String hashField;
        //获取今天是一年当中的第几天
        //判断周期性限购
        if (buyLimitType == BuyLimitType.Day) {
            hashField = userId + "_day_" + createTime.getYear() + createTime.getDayOfYear();
        } else if (buyLimitType == BuyLimitType.Week) {
            int weekOfYear = createTime.get(WeekFields.of(Locale.getDefault()).weekOfWeekBasedYear());
            hashField = userId + "_week_" + createTime.getYear() + weekOfYear;
        } else if (buyLimitType == BuyLimitType.Month) {
            //获取今天是一年当中的第几个月
            hashField = userId + "_month_" + createTime.getYear() + createTime.getMonthValue();
        } else {
            hashName = HASH_NAME + tuanId;
            hashField = String.valueOf(userId);
        }
        Long count = redisService.hashDecrement(hashName, hashField, buyCount);
        return count.intValue();
    }
}
