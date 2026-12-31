package com.jd.mallcoo.custom.core.repository.mongo.suning;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.MemberTradeRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * @author : penghaiqing3
 * @date : 2024/6/11 16:07
 * @desc : 文件描述
 */
@Repository
public class MemberTradeRecordRepository extends BaseIDRepository<MemberTradeRecord> {

    public MemberTradeRecord getTradeRecord(long mallID, long userId, String orderNo) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("userId").is(userId)
                .and("orderNo").is(orderNo);
        return queryOne(criteria,true);
    }

    public MemberTradeRecord getTradeRecord(long mallID, String orderNo) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("orderNo").is(orderNo);
        return queryOne(criteria,true);
    }

    public MemberTradeRecord getTradeRecordByTradeId(long mallID, String tradeId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("mcRefId").is(tradeId);
        return queryOne(criteria,true);
    }

    public void saveOrUpdate(MemberTradeRecord tradeRecord) {
        if(tradeRecord.getId()>0)
        {
            Map<String, Object> fields = new HashMap<>();
            fields.put("coupons",tradeRecord.getCoupons());
            fields.put("tradeStatus",tradeRecord.getTradeStatus());
            fields.put(DBConsts.UPDATE_TIME, LocalDateTime.now());
            updateFieldsById(tradeRecord.getId(),fields);
        }
        else{
            saveEntity(tradeRecord);
        }
    }

    public boolean existMallTrade(long mallId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        return this.mongoTemplate.exists(new Query(criteria),MemberTradeRecord.class);
    }
}
