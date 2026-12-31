package com.jd.paas.custom.api.core.repository.mongo.experience;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.experience.ExperiencePassword;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 体验口令Repository
 */
@Repository
public class ExperiencePasswordRepository extends GrandJoyBaseRepository<ExperiencePassword, Long> {

    /**
     * 根据口令内容和商场ID查找口令
     */
    public ExperiencePassword findByPasswordContent(Long activityId,String passwordContent) {
        if (passwordContent == null ) {
            return null;
        }
        
        Criteria criteria = Criteria.where("activityId").is(activityId)
            .and("passwordContent").is(passwordContent)
            .and("IsDel").is(false)        // 过滤软删除的记录
            .and("BizStatus").is(1);       // 过滤业务状态正常的记录
        
        return get(new Query(criteria), ReadPreference.primaryPreferred());
    }
}