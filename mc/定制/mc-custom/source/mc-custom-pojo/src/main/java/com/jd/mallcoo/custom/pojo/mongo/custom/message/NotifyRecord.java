package com.jd.mallcoo.custom.pojo.mongo.custom.message;

import com.jd.mallcoo.custom.common.enums.message.ChannelEnum;
import com.jd.mallcoo.custom.common.enums.message.SendResultEnum;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 14:33
 * @desc : 通知记录
 */
@Document(collection = "NotifyRecord")
public class NotifyRecord extends BaseIDEntity {

    /**
     * 配置ID
     */
    private Long settingId;

    /**
     * 发送记录单号
     */
    private String recordNo;

    /**
     * 批次号
     */
    private String BatchNo;

    /**
     * 用户消费信息
     */
    private UserConsumeInfo consumeInfo;

    /**
     * 通知对象
     */
    private NotifyRecipient recipient;

    /**
     * 通知对象企微账户ID
     */
    private Integer weComId;

    /**
     * 通知对象企微账户ID
     */
    private String weComUserId;

    /**
     * 通知渠道 1:企业微信
     */
    private Integer channel = ChannelEnum.WeCom.getCode();

    /**
     * 通知渠道 1:企业微信
     */
    private String channelName;

    /**
     * 发送内容
     */
    private NotifyTemplate template;

    /**
     * 发送结果
     */
    private Integer sendResult = SendResultEnum.UnKnow.getCode();

    /**
     * 发送结果
     */
    private String sendResultName;

    /**
     * 失败原因
     */
    private String reason;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public NotifyRecipient getRecipient() {
        return recipient;
    }

    public void setRecipient(NotifyRecipient recipient) {
        this.recipient = recipient;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public NotifyTemplate getTemplate() {
        return template;
    }

    public void setTemplate(NotifyTemplate template) {
        this.template = template;
    }

    public Integer getSendResult() {
        return sendResult;
    }

    public void setSendResult(Integer sendResult) {
        this.sendResult = sendResult;
    }

    public String getSendResultName() {
        return sendResultName;
    }

    public void setSendResultName(String sendResultName) {
        this.sendResultName = sendResultName;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getBatchNo() {
        return BatchNo;
    }

    public void setBatchNo(String batchNo) {
        BatchNo = batchNo;
    }

    public Integer getWeComId() {
        return weComId;
    }

    public void setWeComId(Integer weComId) {
        this.weComId = weComId;
    }

    public String getWeComUserId() {
        return weComUserId;
    }

    public void setWeComUserId(String weComUserId) {
        this.weComUserId = weComUserId;
    }

    public Long getSettingId() {
        return settingId;
    }

    public void setSettingId(Long settingId) {
        this.settingId = settingId;
    }

    public UserConsumeInfo getConsumeInfo() {
        return consumeInfo;
    }

    public void setConsumeInfo(UserConsumeInfo consumeInfo) {
        this.consumeInfo = consumeInfo;
    }
}
