package com.jd.mallcoo.custom.core.repository.mongo.zhaoshang;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang.AgreementAutoRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025-04-21
 */
@Repository
public class AgreementAutoRecordRepository extends BaseIDRepository<AgreementAutoRecord> {

    public boolean exists(long mallId,long userId,long configId){
        Criteria criteria = Criteria.where("ConfigId").is(configId).and("UserId").is(userId).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.exists(new Query(criteria),AgreementAutoRecord.class);
    }
}
