package com.jd.mallcoo.custom.core.repository.mongo.hj;

import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJBroadcastRegistrationRecord;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-04-13
 */
@Repository
public class BroadcastRegistrationRecordRepository extends BaseIDRepository<HJBroadcastRegistrationRecord> {

    @Autowired
    public AutoIncrementedRepository autoIncrementedRepository;
    /**
     * 根据主键ID和UserID
     * @return
     */
    public HJBroadcastRegistrationRecord getRecordByIdAndUserId(long id,long userId,long mallId){
        var where = Criteria.where("UserId")
                .is(userId)
                .and(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(where),HJBroadcastRegistrationRecord.class);
    }

    /**
     * 取消订单
     * @return
     */
    public boolean cancelOrder(long id){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        OperateLog log=new OperateLog(LoginUtil.getUserId(),"",LocalDateTime.now(),"取消订单");
        update.set("OrderStatus", -1);
        update.push("Logs",log);
        update.set("AuditStatus", 0);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJBroadcastRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 创建记录
     * @param record
     * @return
     */
    public HJBroadcastRegistrationRecord createRecord(HJBroadcastRegistrationRecord record)
    {
        var orderNo = autoIncrementedRepository.getNextCode("HJBR", record.getMallid(), HJBroadcastRegistrationRecord.class.getName(),
                "OrderNo", "0000000000");
        //region 基础字段
        record.setOrderNo(orderNo);
        record.setCreateTime(LocalDateTime.now());
        record.setUpdateTime(LocalDateTime.now());
        record.setIsDel(false);
        //endregion
        record.setOrderStatus(1);
        record.setAuditStatus(1);
        record.setBroadcastStatus(0);
        return  mongoTemplate.insert(record);
    }

    public boolean addLogs(long id,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs",log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJBroadcastRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }
}
