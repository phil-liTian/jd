package com.jd.mallcoo.sms.center.service.core.repository.mongo;

import com.jd.mallcoo.sms.center.common.enums.sendRecord.InvokeAPIStatusEnum;
import com.jd.mallcoo.sms.center.common.enums.sendRecord.SendStatusEnum;
import com.jd.mallcoo.sms.center.pojo.mongo.SendRecord.SendRecord;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-07-25
 */
@Repository
public class SendRecordRepo extends SMSCenterBaseRepo<SendRecord, Long> {
    /**
     * 根据thirdMsgId和supplier获取数据
     *
     * @param thirdMsgId
     * @return
     */
    public SendRecord getRecordByThirdMsgIdAndSupplier(String supplier, String thirdMsgId,long mallId) {
        Criteria criteria = Criteria.where("ThirdMsgId").is(thirdMsgId).and("Supplier").is(supplier);
        if(mallId>0){
            criteria=criteria.and("MallID").is(mallId);
        }
        return get(new Query(criteria),ReadPreference.primaryPreferred());
    }

    /**
     * 根据thirdMsgId和supplier获取数据
     *
     * @param thirdMsgId
     * @return
     */
    public SendRecord getRecordByThirdMsgIdAndSupplier(String supplier, String thirdMsgId,long mallId,String msgId) {
        Criteria criteria = Criteria.where("Supplier").is(supplier);
        if(mallId>0){
            criteria=criteria.and("MallID").is(mallId);
        }
        if(!StringUtils.isEmpty(thirdMsgId)){
            criteria=criteria.and("ThirdMsgId").is(thirdMsgId);
        }
        if(!StringUtils.isEmpty(msgId)){
            criteria=criteria.and("MsgId").is(msgId);
        }
        return get(new Query(criteria),ReadPreference.primaryPreferred());
    }
    /**
     * 更新调用接口状态
     *
     * @return
     */
    public SendRecord updateInvokeAPIStatus(long id, InvokeAPIStatusEnum invokeAPIStatus, String remarks, String thirdMsgId) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id);
        Update update = new Update();
        update.set("InvokeAPIStatus", invokeAPIStatus);
        update.set("InvokeAPITime", LocalDateTime.now());
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        if (invokeAPIStatus == InvokeAPIStatusEnum.FAIL) { //如果失败  则发送失败
            update.set("SendStatus", SendStatusEnum.SEND_FAIL);
        } else {  //如果成功  则发送结果是未确定
            update.set("SendStatus", SendStatusEnum.UN_CONFIRMED);
        }
        if (!StringUtils.isEmpty(thirdMsgId)) {
            update.set("ThirdMsgId", thirdMsgId);
        }
        if (!StringUtils.isEmpty(remarks)) {
            update.set("Remarks", remarks);
        }
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, SendRecord.class);
    }

    /**
     * 变更发送状态
     *
     * @return
     */
    public SendRecord updateSendStatus(long id, SendStatusEnum sendStatus, String remarks, Integer number) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id);
        Update update = new Update();
        update.set("SendStatus", sendStatus);
        update.set("ReceiveSendStatusTime", LocalDateTime.now());
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        if (number != null) {
            update.set("Number", number);
        }
        if (!StringUtils.isEmpty(remarks)) {
            update.set("Remarks", remarks);
        }
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, SendRecord.class);
    }

    /**
     * 根据mallId和id获取记录详情
     *
     * @return
     */
    public SendRecord getRecordByMallIdAndId(long mallId, long id) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and(DBConst.ID).is(id);
        return get(new Query(criteria),ReadPreference.primaryPreferred());
    }

    /**
     * 变更mq推送状态
     *
     * @param mallId
     * @param id
     * @param hasSendMq
     * @return
     */
    public SendRecord UpdateSendMqStatus(long mallId, long id, boolean hasSendMq) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and(DBConst.ID).is(id);
        Update update = new Update();
        update.set("IsSendMq", hasSendMq);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, SendRecord.class);
    }

    /**
     * 获取所有需要发送的数据(调用接口失败的数据)
     * @return
     */
    public List<SendRecord> getToBePushedRecordListByInvokeAPIFail() {
        Criteria criteria = Criteria.where("IsSendMq").is(false).and("InvokeAPIStatus").is(InvokeAPIStatusEnum.FAIL);
        return getList(new Query(criteria));
    }

      /**
     * 获取所有需要发送的数据(调用接口失败的数据)
     * @return
     */
    public List<SendRecord> getToBePushedRecordListByInvokeAPISUCCESS() {
        Criteria criteria = Criteria.where("IsSendMq").is(false).and("InvokeAPIStatus").is(InvokeAPIStatusEnum.SUCCESS).and("IsThirdPushResults").is(false);
        return getList(new Query(criteria));
    }
    /**
     * 获取所有需要发送的数据
     * @return
     */
    public List<SendRecord> getToBePushedRecordList() {
        Criteria criteria = Criteria.where("IsSendMq").is(false)
                .and("InvokeAPIStatus").is(InvokeAPIStatusEnum.SUCCESS)
                .and("IsThirdPushResults").is(true)
                .and("InvokeAPITime").lt(LocalDateTime.now().plusDays(-5));
        return getList(new Query(criteria));
    }
}
