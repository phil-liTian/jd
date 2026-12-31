package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.xingdong;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongExchangeRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 型动计划兑换记录Repository
 * @author liuxiaoqing45
 * @date 2026-01-15
 */
@Repository
public class XingdongExchangeRecordRepository extends BaseIDRepository<XingdongExchangeRecord> {

    /**
     * 根据商场ID和兑换码获取兑换记录
     * @param mallId
     * @param exchangeCode
     * @return
     */
    public XingdongExchangeRecord getRecord(long mallId, String exchangeCode){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ExchangeCode").is(exchangeCode);
        return mongoTemplate.findOne(new Query(criteria), XingdongExchangeRecord.class);
    }

    /**
     * 根据商场ID和用户ID获取兑换记录列表
     * @param mallId
     * @param userId
     * @return
     */
    public List<XingdongExchangeRecord> getRecordsByUser(long mallId, String userId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongExchangeRecord.class);
    }

    /**
     * 根据商场ID和权益ID获取兑换记录列表
     * @param mallId
     * @param rightsId
     * @return
     */
    public List<XingdongExchangeRecord> getRecordsByRights(long mallId, long rightsId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("RightsId").is(rightsId)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongExchangeRecord.class);
    }

    /**
     * 根据商场ID和活动ID获取兑换记录列表
     * @param mallId
     * @param activityId
     * @return
     */
    public List<XingdongExchangeRecord> getRecordsByActivity(long mallId, long activityId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ActivityId").is(activityId)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongExchangeRecord.class);
    }

    /**
     * 根据商场ID和状态获取兑换记录列表
     * @param mallId
     * @param status
     * @return
     */
    public List<XingdongExchangeRecord> getRecordsByStatus(long mallId, int status){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("Status").is(status)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongExchangeRecord.class);
    }

    /**
     * 根据商场ID和时间范围获取兑换记录列表
     * @param mallId
     * @param startTime
     * @param endTime
     * @return
     */
    public List<XingdongExchangeRecord> getRecordsByTimeRange(long mallId, long startTime, long endTime){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ExchangeTime").gte(startTime).lte(endTime)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongExchangeRecord.class);
    }
}