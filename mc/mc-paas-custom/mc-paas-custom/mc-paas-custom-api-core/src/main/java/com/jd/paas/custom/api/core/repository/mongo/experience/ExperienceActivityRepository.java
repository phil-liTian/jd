package com.jd.paas.custom.api.core.repository.mongo.experience;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceActivity;
import org.springframework.stereotype.Repository;

import java.util.HashMap;
import java.util.Map;

/**
 * 体验活动Repository
 */
@Repository
public class ExperienceActivityRepository extends GrandJoyBaseRepository<ExperienceActivity, Long> {

    /**
     * 根据字符串ID查找活动
     */
    public ExperienceActivity findByStringId(Long activityId) {
        if (activityId == null) {
            return null;
        }
        
        return get(activityId);
    }

    /**
     * 更新活动的已兑换数量
     */
    public void updateExchangedCount(Long activityId, Integer exchangedCount) {
        Map<String, Object> update = new HashMap<>();
        update.put("exchangedCount", exchangedCount);
        updateOne(activityId, update);
    }

}