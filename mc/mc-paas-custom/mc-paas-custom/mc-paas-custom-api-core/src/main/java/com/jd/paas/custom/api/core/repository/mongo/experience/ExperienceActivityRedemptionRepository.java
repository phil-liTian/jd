package com.jd.paas.custom.api.core.repository.mongo.experience;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceActivityRedemption;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class ExperienceActivityRedemptionRepository extends GrandJoyBaseRepository<ExperienceActivityRedemption, Long> {

    public List<ExperienceActivityRedemption> findByActivityIdAndStatusIn(long activityId, List<Integer> statuses) {
        Criteria criteria = Criteria.where("activityId").is(activityId).and("status").in(statuses);
        Query query = new Query(criteria);
        return getList(query);
    }

    public void updateStatusById(long id, int status) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id);
        Query query = new Query(criteria);
        getMongoTemplate().updateFirst(query, new Update().set("status", status), ExperienceActivityRedemption.class);
    }

}