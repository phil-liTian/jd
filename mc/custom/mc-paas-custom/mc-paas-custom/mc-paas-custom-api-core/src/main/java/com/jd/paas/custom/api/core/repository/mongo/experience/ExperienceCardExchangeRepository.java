package com.jd.paas.custom.api.core.repository.mongo.experience;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceCardExchange;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 体验卡兑换记录Repository
 */
@Repository
public class ExperienceCardExchangeRepository extends GrandJoyBaseRepository<ExperienceCardExchange, Long> {

    /**
     * 查找用户的体验卡兑换记录
     * @param userId 用户ID
     * @param userPhone 用户手机号
     * @param activityId 活动ID（可选，为null时查找所有活动）
     * @param mallId 商场ID
     * @param onlyActive 是否只查找未过期的记录
     * @return 兑换记录
     */
    public ExperienceCardExchange findUserExchange(Long userId, String userPhone, Long activityId, Long mallId, boolean onlyActive) {
        if (mallId == null) {
            return null;
        }
        
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId);
        
        // 如果指定了活动ID，则添加活动ID条件
        if (activityId != null) {
            criteria.and("activityId").is(activityId);
        }
        
        // 如果只查找未过期的记录，添加过期时间和删除状态条件
        if (onlyActive) {
            LocalDateTime now = LocalDateTime.now();
            criteria.and("cardExpiryDate").gt(now) // 体验卡未过期
                    .and("IsDel").ne(true); // 未删除
        }
        
        // 用户ID和手机号匹配 - 实际调用中两者都是必有的，直接使用AND条件
        if (userId == null || userPhone == null) {
            return null; // 缺少必要的用户标识，无法查询
        }
        
        // 同时匹配用户ID和手机号，确保数据准确性
        criteria.and("userId").is(userId)
                .and("userPhone").is(userPhone);
        
        return get(new Query(criteria), ReadPreference.primaryPreferred());
    }

    /**
     * 查找用户的活跃体验卡（未过期的）
     * @param userId 用户ID
     * @param userPhone 用户手机号
     * @param mallId 商场ID
     * @return 活跃的体验卡记录
     */
    public ExperienceCardExchange findActiveUserCard(Long userId, String userPhone, Long mallId) {
        return findUserExchange(userId, userPhone, null, mallId, true);
    }
}