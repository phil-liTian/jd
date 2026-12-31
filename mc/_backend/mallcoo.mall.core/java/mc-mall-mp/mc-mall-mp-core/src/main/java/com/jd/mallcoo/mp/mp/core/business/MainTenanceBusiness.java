package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.pojo.entity.bi.TotalStats;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.TotalStatsRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

/**
 * 维保数据统计 Business
 * 对应C#中的 Mc.BI.Library.Business.MainTenanceBusiness
 *
 * @author mallcoo
 */
@Service
public class MainTenanceBusiness {

    private static final String TOTAL_USERS_KEY = "TotalUsers";

    @Autowired
    private TotalStatsRepository totalStatsRepository;

    @Autowired
    private RedisTemplate<String, Object> redisTemplate;

    /**
     * 获取商场总用户数
     *
     * @param mallId 商场ID
     * @return 总用户数
     */
    public Long getMallTotalUsers(Long mallId) {
        String cacheKey = TOTAL_USERS_KEY + mallId;
        Long totalUsers = getCacheValue(cacheKey);

        if (totalUsers == null || totalUsers <= 0) {
            TotalStats totalStats = totalStatsRepository.getByMallID(mallId);
            if (totalStats != null) {
                totalUsers = totalStats.getUserCount() != null ? totalStats.getUserCount() : 0L;
                setCacheValue(cacheKey, totalUsers, 30, TimeUnit.MINUTES);
            } else {
                totalUsers = 0L;
            }
        }

        return totalUsers;
    }

    @SuppressWarnings("unchecked")
    private Long getCacheValue(String key) {
        try {
            Object value = redisTemplate.opsForValue().get(key);
            if (value instanceof Number) {
                return ((Number) value).longValue();
            }
            return null;
        } catch (Exception e) {
            return null;
        }
    }

    private void setCacheValue(String key, Object value, long timeout, TimeUnit unit) {
        try {
            redisTemplate.opsForValue().set(key, value, timeout, unit);
        } catch (Exception e) {
            // 缓存设置失败不影响主流程
        }
    }
}
