package com.jd.mallcoo.sms.center.pojo.mongo.SendRecord;

import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.fasterxml.jackson.datatype.jsr310.deser.LocalDateTimeDeserializer;
import com.fasterxml.jackson.datatype.jsr310.ser.LocalDateTimeSerializer;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.enums.SmsType;
import com.jd.mallcoo.sms.center.common.enums.sendRecord.InvokeAPIStatusEnum;
import com.jd.mallcoo.sms.center.common.enums.sendRecord.SendStatusEnum;
import com.jd.mallcoo.sms.center.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-07-25
 */
@Document(collection = "SendRecord")
public class SendRecord extends BaseMallIdEntity {

    //region 短信配置相关数据
    private String settingId;
    /**
     * 账号
     */
    @Field("UserId")
    private String userId;
    /**
     * 供应商
     */
    @Field("Supplier")
    private String supplier;
    /**
     * 发送类型 默认0验证短信 1营销短信 2单发营销 3彩信短信
     */
    @Field("SmsSendType")
    private SmsSendTypeEnum smsSendType;
    /**
     * 短信类型 国内or国际
     */
    @Field("SmsType")
    private SmsType smsType;
    /**
     * TracingId
     */
    @Field("TracingId")
    private String tracingId;
    /**
     * 是否第三方推送结果
     */
    @Field("IsThirdPushResults")
    private  boolean HasThirdPushResults;
    //endregion
    //region 发送相关内容
    /**
     * 业务传参
     */
    private  String SendRequestStr;
    //endregion
    //region 状态
    /**
     * 调用接口的状态
     */
    @Field("InvokeAPIStatus")
    private InvokeAPIStatusEnum  invokeAPIStatus;

    /**
     * 调用第三方接口的时间
     */
    @Field("InvokeAPITime")
    @JsonDeserialize(using = LocalDateTimeDeserializer.class)
    @JsonSerialize(using = LocalDateTimeSerializer.class)
    private LocalDateTime invokeAPITime;

    /**
     * 发送状态
     */
    @Field("SendStatus")
    private SendStatusEnum sendStatus;

    /**
     * 获得回调的时间
     */
    @Field("ReceiveSendStatusTime")
    @JsonDeserialize(using = LocalDateTimeDeserializer.class)
    @JsonSerialize(using = LocalDateTimeSerializer.class)
    private LocalDateTime receiveSendStatusTime;
    //endregion
    //region 数量相关
    /**
     * 总条数
     */
    @Field("Number")
    private  int number ;
    //endregion
    //region 记录id
    /**
     * 第三方返回的记录ID
     */
    @Field("ThirdMsgId")
    private  String thirdMsgId;
    /**
     * 调用方的MsgId
     */
    @Field("MsgId")
    private String msgId;
    //endregion
    /**
     * 最后的状态结果
     */
    @Field("Remarks")
    private  String remarks;

    /**
     * 是否推送mq
     */
    @Field("IsSendMq")
    private  boolean hasSendMq;
    /**
     * 数量
     */
    @Field("PushCount")
    private  int pushCount;

    /**
     * 是否推送结果
     */
    @Field("IsPushResults")
    private  boolean hasPushResults;

    public boolean isHasPushResults() {
        return hasPushResults;
    }

    public void setHasPushResults(boolean hasPushResults) {
        this.hasPushResults = hasPushResults;
    }

    public int getPushCount() {
        return pushCount;
    }

    public void setPushCount(int pushCount) {
        this.pushCount = pushCount;
    }

    public LocalDateTime getInvokeAPITime() {
        return invokeAPITime;
    }

    public void setInvokeAPITime(LocalDateTime invokeAPITime) {
        this.invokeAPITime = invokeAPITime;
    }

    public LocalDateTime getReceiveSendStatusTime() {
        return receiveSendStatusTime;
    }

    public void setReceiveSendStatusTime(LocalDateTime receiveSendStatusTime) {
        this.receiveSendStatusTime = receiveSendStatusTime;
    }

    public boolean isHasSendMq() {
        return hasSendMq;
    }

    public void setHasSendMq(boolean hasSendMq) {
        this.hasSendMq = hasSendMq;
    }

    public String getSendRequestStr() {
        return SendRequestStr;
    }

    public void setSendRequestStr(String sendRequestStr) {
        SendRequestStr = sendRequestStr;
    }

    public String getSettingId() {
        return settingId;
    }

    public void setSettingId(String settingId) {
        this.settingId = settingId;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getSupplier() {
        return supplier;
    }

    public void setSupplier(String supplier) {
        this.supplier = supplier;
    }

    public SmsSendTypeEnum getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(SmsSendTypeEnum smsSendType) {
        this.smsSendType = smsSendType;
    }

    public SmsType getSmsType() {
        return smsType;
    }

    public void setSmsType(SmsType smsType) {
        this.smsType = smsType;
    }

    public String getTracingId() {
        return tracingId;
    }

    public void setTracingId(String tracingId) {
        this.tracingId = tracingId;
    }

    public boolean isHasThirdPushResults() {
        return HasThirdPushResults;
    }

    public void setHasThirdPushResults(boolean hasThirdPushResults) {
        HasThirdPushResults = hasThirdPushResults;
    }

    public InvokeAPIStatusEnum getInvokeAPIStatus() {
        return invokeAPIStatus;
    }

    public void setInvokeAPIStatus(InvokeAPIStatusEnum invokeAPIStatus) {
        this.invokeAPIStatus = invokeAPIStatus;
    }

    public SendStatusEnum getSendStatus() {
        return sendStatus;
    }

    public void setSendStatus(SendStatusEnum sendStatus) {
        this.sendStatus = sendStatus;
    }

    public int getNumber() {
        return number;
    }

    public void setNumber(int number) {
        this.number = number;
    }

    public String getThirdMsgId() {
        return thirdMsgId;
    }

    public void setThirdMsgId(String thirdMsgId) {
        this.thirdMsgId = thirdMsgId;
    }

    public String getMsgId() {
        return msgId;
    }

    public void setMsgId(String msgId) {
        this.msgId = msgId;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
