package com.jd.mallcoo.tuan.api.core.repository.redis;

import com.jd.mallcoo.tuan.common.cache.RedisService;
import com.jd.mallcoo.tuan.common.enums.UserRiskLevel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.Duration;

@Component
public class UserRiskRepository {

    private static final String riskFormat = "UserRisk:{%s}:{%s}";

    @Autowired
    private RedisService redisService;

    /**
     * 设置用户的风险等级
     * 这个逻辑有很多的问题
     * todo:这个逻辑不支持覆盖和提升等级
     */
    public void setUserRisk(long mallId, long userId, Duration timeSpan, UserRiskLevel userRiskLevel) {
        redisService.setCacheObject(String.format(riskFormat, mallId, userId), userRiskLevel.getCode(), timeSpan);
    }

    /**
     * 查询用户会员等级是否满足
     */
    public boolean checkUserRisk(long mallId, long userId, UserRiskLevel userRiskLevel) {
        Integer userRiskCache = redisService.getCacheObject(String.format(riskFormat, mallId, userId), Integer.class);
        if (userRiskCache != null) {
            return userRiskCache >= userRiskLevel.getCode();
        }
        return false;
    }
}
