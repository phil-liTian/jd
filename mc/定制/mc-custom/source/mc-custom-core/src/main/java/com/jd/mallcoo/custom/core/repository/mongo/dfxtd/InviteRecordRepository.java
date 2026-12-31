package com.jd.mallcoo.custom.core.repository.mongo.dfxtd;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd.DFXTDInviteRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;


@Repository
public class InviteRecordRepository extends BaseIDRepository<DFXTDInviteRecord> {


    public boolean changeRewardStatus(long id, Integer rewardStatus){
        Query query = new Query(Criteria.where(DBConsts.ID).is(id));
        Update update = new Update();
        if(rewardStatus != null){
            update.set("RewardStatus", rewardStatus);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.updateFirst(query, update, XHStoredOrder.class);
        return updateResult.getModifiedCount() > 0;
    }


}
