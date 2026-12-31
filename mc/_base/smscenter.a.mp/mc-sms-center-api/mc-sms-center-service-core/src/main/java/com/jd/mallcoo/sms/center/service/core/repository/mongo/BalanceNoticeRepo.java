package com.jd.mallcoo.sms.center.service.core.repository.mongo;

import com.jd.mallcoo.sms.center.common.enums.SmsBalanceNoticeStatus;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsBalanceNotice;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-02-22
 */
@Repository
public class BalanceNoticeRepo extends SMSCenterBaseRepo<SmsBalanceNotice, Long> {

    /**
     * 获取正常的通知列表
     * @return
     */
    public List<SmsBalanceNotice> getSmsBalanceNoticeList(){
        Criteria criteria = Criteria.where("Status").is(SmsBalanceNoticeStatus.NORMAL.getCode());
        return mongoTemplate.find(new Query(criteria),SmsBalanceNotice.class);
    }
}
