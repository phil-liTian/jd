package com.jd.mallcoo.sms.center.service.core.repository.mongo;

import com.jd.mallcoo.sms.center.pojo.mongo.SmsVCode;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-08-08
 */
@Repository
public class SmsVCodeRepo extends SMSCenterBaseRepo<SmsVCode, Long> {

    /**
     * 获取SmsVCode
     * @return
     */
    public SmsVCode getLastCode(long mallId,String  businessType,String mobile) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("BusinessType").is(businessType).and("Mobile").is(mobile);
        Query query=new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC,DBConst.ID));
        return mongoTemplate.findOne(new Query(criteria), SmsVCode.class);
    }

    /**
     * 获取SmsVCode
     * @param mallId
     * @param businessType
     * @param mobile
     * @param code
     * @return
     */
    public SmsVCode getLastCode(long mallId,String  businessType,String mobile,String code){
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("BusinessType").is(businessType).and("Mobile").is(mobile)
                .and("Code").is(code);
        Query query=new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC,DBConst.ID));
        return mongoTemplate.findOne(new Query(criteria), SmsVCode.class);
    }

    /**
     * 批量更新超时时间
     * @param mallId
     * @param businessType
     * @param mobile
     */
    public  void batchUpdateExpireTime(long mallId,String businessType,String mobile,long id)
    {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("BusinessType").is(businessType).and("Mobile").is(mobile)
                .and(DBConst.ID).ne(id);
        Query query=new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC,DBConst.ID));
        Update update=new Update();
        update.set("ExpireTime", LocalDateTime.now());
        mongoTemplate.updateMulti(new Query(criteria), update,SmsVCode.class);
    }
}
