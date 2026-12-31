package com.jd.mallcoo.crm.job.bizlog.repository;

import com.jd.mallcoo.crm.job.bizlog.entity.BizLogEntity;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class BizLogRepo {

    @Autowired
    @Qualifier("mongoTemplate")
    private MongoTemplate mongoTemplate;

    public boolean insert(BizLogEntity entity) {
        mongoTemplate.insert(entity);
        return StringUtils.isNotBlank(entity.ID);
    }

    public boolean insert(List<BizLogEntity> list) {
        mongoTemplate.insert(list, BizLogEntity.class);
        return true;
    }
}
