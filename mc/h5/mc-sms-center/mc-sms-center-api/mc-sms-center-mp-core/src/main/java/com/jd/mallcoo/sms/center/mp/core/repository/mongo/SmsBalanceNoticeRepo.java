package com.jd.mallcoo.sms.center.mp.core.repository.mongo;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsBalanceNotice;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Iterator;
import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2024-01-23
 */
@Repository
public class SmsBalanceNoticeRepo extends SMSCenterBaseRepo<SmsBalanceNotice, Long> {

    public SmsBalanceNotice findOneAndUpdate(Map<String, Object> according, Map<String, Object> updateMap){

        Query query = Query.query(this.criteriaDefinition(according));
        Update update = new Update();
        Iterator var8 = updateMap.entrySet().iterator();

        while(var8.hasNext()) {
            Map.Entry<String, Object> e = (Map.Entry)var8.next();
            update.set((String)e.getKey(), e.getValue());
        }
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(query, update,options,SmsBalanceNotice.class);
    }

    /**
     * 变更状态
     *
     * @param Id
     * @param status
     * @return
     */
    public SmsBalanceNotice updateStatus(long Id, int status) {
        Criteria criteria = Criteria.where(DBConst.ID).is(Id).and(DBConst.IS_DEL).ne(true);
        if (status == 0) {
            criteria.and("Status").is(1);
        } else if (status == 1) {
            criteria.and("Status").is(0);
        }
        var currentUser=AuthContextUtil.getCurrentUser();
        Update update = new Update();
        update.set("Status", status);
        update.set(DBConst.UPDATER_ID, currentUser.getId());
        update.set(DBConst.UPDATER, currentUser.getName());
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, SmsBalanceNotice.class);
    }

    /**
     * 删除
     *
     * @param Id
     * @return
     */
    public SmsBalanceNotice delete(long Id) {
        Criteria criteria = Criteria.where(DBConst.ID).is(Id).and(DBConst.IS_DEL).ne(true);
        Update update = new Update();
        update.set(DBConst.IS_DEL, true);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, SmsBalanceNotice.class);
    }

    /**
     * 更具原始ID获取数据
     * @return
     */
    public SmsBalanceNotice getSmsBalanceNoticeById(long originalId){
        Criteria criteria = Criteria.where("OriginalId").is(originalId);
        return mongoTemplate.findOne(new Query(criteria),SmsBalanceNotice.class);
    }
}
