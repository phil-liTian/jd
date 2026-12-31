package com.jd.mallcoo.crm.message.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * 会员等级变更 MQ 事件
 */
public class GradeChangeMqEvent extends BaseMqMsg {
    /**
     * 用户UID[为0表示未绑定猫酷用户]
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * 变更前卡等级（卡代码）
     */
    private Long beforeCardTypeId;

    /**
     * 变更后卡等级（卡代码）
     */
    private Long afterCardTypeId;

    /**
     * 变更类型（1为升级，2为降级） 必填
     */
    private int changeType;

    /**
     * 变更时间（年-月-日 时：分：秒） 必填
     */
    private LocalDateTime changeTime;

    /**
     * 变更备注
     */
    private String remark;

    /**
     * 升降级规则ID
     */
    private Long gradeChangeRuleId;

    /**
     * 升降级变更类型：1代表自动升降级，2代表手工调整
     */
    private Integer gradeChangeType;

    /**
     * 触发升级商场ID
     */
    private Long triggerProjectId;

    /**
     * 等级变更记录Id
     */
    private Long gradeChangeId;


    /**
     * 是否发送消息
     */
    @JsonProperty("isMessageSwitch")
    private Boolean messageSwitch;

    /**
     * 发送时间
     */
    private LocalDateTime sendTime;

    /**
     * 业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
     */
    private Integer businessType;

    /**
     * 业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
     */
    private String businessName;

    /**
     * 业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
     */
    private String businessParameter;

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public String getBusinessName() {
        return businessName;
    }

    public void setBusinessName(String businessName) {
        this.businessName = businessName;
    }

    public String getBusinessParameter() {
        return businessParameter;
    }

    public void setBusinessParameter(String businessParameter) {
        this.businessParameter = businessParameter;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public Long getBeforeCardTypeId() {
        return beforeCardTypeId;
    }

    public void setBeforeCardTypeId(Long beforeCardTypeId) {
        this.beforeCardTypeId = beforeCardTypeId;
    }

    public Long getAfterCardTypeId() {
        return afterCardTypeId;
    }

    public void setAfterCardTypeId(Long afterCardTypeId) {
        this.afterCardTypeId = afterCardTypeId;
    }

    public int getChangeType() {
        return changeType;
    }

    public void setChangeType(int changeType) {
        this.changeType = changeType;
    }

    public LocalDateTime getChangeTime() {
        return changeTime;
    }

    public void setChangeTime(LocalDateTime changeTime) {
        this.changeTime = changeTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getGradeChangeRuleId() {
        return gradeChangeRuleId;
    }

    public void setGradeChangeRuleId(Long gradeChangeRuleId) {
        this.gradeChangeRuleId = gradeChangeRuleId;
    }

    public Integer getGradeChangeType() {
        return gradeChangeType;
    }

    public void setGradeChangeType(Integer gradeChangeType) {
        this.gradeChangeType = gradeChangeType;
    }

    public Long getTriggerProjectId() {
        return triggerProjectId;
    }

    public void setTriggerProjectId(Long triggerProjectId) {
        this.triggerProjectId = triggerProjectId;
    }

    public Long getGradeChangeId() {
        return gradeChangeId;
    }

    public void setGradeChangeId(Long gradeChangeId) {
        this.gradeChangeId = gradeChangeId;
    }

    public Boolean getMessageSwitch() {
        return messageSwitch;
    }

    public void setMessageSwitch(Boolean messageSwitch) {
        this.messageSwitch = messageSwitch;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }
}
