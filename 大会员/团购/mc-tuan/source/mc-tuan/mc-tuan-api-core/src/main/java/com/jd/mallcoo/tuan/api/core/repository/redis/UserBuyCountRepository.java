package com.jd.mallcoo.tuan.api.core.repository.redis;

import com.jd.mallcoo.tuan.common.cache.RedisService;
import com.jd.mallcoo.tuan.common.enums.BuyLimitType;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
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

    public int getBuyCount(long tuanId, long userId) {
        Integer count = redisService.hashGet(HASH_NAME + tuanId, String.valueOf(userId), Integer.class);
        return count != null ? count : 0;
    }

    public int decreBuyCount(long tuanId, long userId, int buyCount) {
        Long count = redisService.hashDecrement(HASH_NAME + tuanId, String.valueOf(userId), buyCount);
        return count.intValue();
    }

    public int getTuanUserBuyCount(long tuanId, long userId, int buyCount, BuyLimitType buyLimitType) {
        LocalDateTime createTime = LocalDateTime.now();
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
        Integer count = redisService.hashGet(hashName, hashField, Integer.class);
        return count != null ? count : 0;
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

    public Integer increBuyCount(Long tuanId, Long userId, Integer buyCount) {
        Long count = redisService.hashIncrement(HASH_NAME + tuanId, String.valueOf(userId), buyCount);
        return count.intValue();
    }

    /**
     * 增加团购购买数量
     */
    public int increTuanBuyCount(long tuanId, long userId, int buyCount, BuyLimitType buyLimitType, LocalDateTime createTime) {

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
        Long count = redisService.hashIncrement(hashName, hashField, buyCount);
        return count.intValue();
    }
}
