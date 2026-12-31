package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy.data;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data.EXTHJBindCarInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredValueCard;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class ExtHJBindCarInfoRepository extends BaseStringRepository<EXTHJBindCarInfo> {


    public EXTHJBindCarInfo updateSync(EXTHJBindCarInfo dbCarInfo)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(dbCarInfo.getId());
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("IsSync",dbCarInfo.isSync());
        update.set("UpdateTime",dbCarInfo.getUpdateTime());
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query, update, options, EXTHJBindCarInfo.class);
    }


}
