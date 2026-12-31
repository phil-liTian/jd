package com.jd.paas.custom.api.core.repository.mongo.experience;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.experience.ExperiencePassword;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceRedemption;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class ExperienceRedemptionRepository extends GrandJoyBaseRepository<ExperienceRedemption, Long> {

    public void updateStatusByCode(Long id, int status) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id);
        Query query = new Query(criteria);
        getMongoTemplate().updateFirst(query, new Update().set("status", status), ExperienceRedemption.class);
    }

}