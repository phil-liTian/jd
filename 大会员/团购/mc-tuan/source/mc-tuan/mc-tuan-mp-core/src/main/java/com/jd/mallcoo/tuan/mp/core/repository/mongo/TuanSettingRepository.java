package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanSetting;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class TuanSettingRepository extends TuanBaseRepository<TuanSetting, Long> {

    public void upsert(TuanSetting tuanSetting) {
        Query query = new Query(Criteria.where(ID).is(1));
        Update update = new Update()
                .set("UsePayCenter", tuanSetting.isUsePayCenter())
                .set("UseOldPayMalls", tuanSetting.getUseOldPayMalls());
        getMongoTemplate().upsert(query, update, TuanSetting.class);
    }
}
