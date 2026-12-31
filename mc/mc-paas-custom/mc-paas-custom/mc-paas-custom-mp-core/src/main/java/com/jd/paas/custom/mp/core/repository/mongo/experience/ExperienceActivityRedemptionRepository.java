package com.jd.paas.custom.mp.core.repository.mongo.experience;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceActivityRedemption;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceRedemption;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

@Repository
public class ExperienceActivityRedemptionRepository extends GrandJoyBaseRepository<ExperienceActivityRedemption, Long> {

    public List<ExperienceActivityRedemption> findExperienceActivityRedemptionList(long activityId) {
        Criteria criteria = Criteria.where("activityId").in(activityId);
        Query query = new Query(criteria);
        return getList(query);
    }

    public long countExperienceActivityRedemption(long activityId) {
        Criteria criteria = Criteria.where("activityId").in(activityId);
        Query query = new Query(criteria);
        return count(query);
    }

    public void batchInsert(List<ExperienceRedemption> redemptions, long activityId, String activityName) {
        if (redemptions == null || redemptions.isEmpty()) {
            return;
        }
        List<ExperienceActivityRedemption> activityRedemptions = new ArrayList<>();
        for (ExperienceRedemption redemption : redemptions) {
            ExperienceActivityRedemption activityRedemption = new ExperienceActivityRedemption();
            activityRedemption.setActivityId(activityId);
            activityRedemption.setActivityName(activityName);
            activityRedemption.setRedemptionId(redemption.getId());
            activityRedemption.setRedemptionCode(redemption.getRedemptionCode());
            activityRedemption.setStatus(1);
            activityRedemptions.add(activityRedemption);
        }
        getMongoTemplate().insertAll(activityRedemptions);
    }

    public List<ExperienceActivityRedemption> findByActivityIdAndStatus(long activityId, int status, int limit) {
        Criteria criteria = Criteria.where("activityId").is(activityId).and("status").is(status);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, DBConst.ID));
        query.limit(limit);
        return getList(query);
    }

    public void updateStatusByIds(List<Long> ids, int status) {
        if (ids == null || ids.isEmpty()) {
            return;
        }
        Criteria criteria = Criteria.where(DBConst.ID).in(ids);
        Query query = new Query(criteria);
        getMongoTemplate().updateMulti(query, new Update().set("status", status), ExperienceActivityRedemption.class);
    }

}
