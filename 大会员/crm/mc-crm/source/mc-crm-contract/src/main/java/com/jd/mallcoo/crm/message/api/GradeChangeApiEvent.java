package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.converter.EnumValueConvert;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

import java.time.LocalDateTime;

/**
 * 会员等级变更 API 事件
 *
 * @author yuanchengman
 * @date 2021-07-23
 */
public class GradeChangeApiEvent extends BaseApiMsg {
    /**
     * 用户UID[为0表示未绑定猫酷用户]
     */
    @JsonProperty("ThirdPartyCardID")
    private String userId;

    /**
     * 变更前卡等级（卡代码）
     */
    @JsonProperty("BeforeCardCode")
    private String beforeCardTypeId;

    /**
     * 变更后卡等级（卡代码）
     */
    @JsonProperty("AfterCardCode")
    private String afterCardTypeId;

    /**
     * 变更类型（0为升级，1为降级） 必填
     */
    @JsonProperty("ChangeType")
    @EnumValueConvert
    private int changeType;

    /**
     * 变更时间（年-月-日 时：分：秒） 必填
     */
    @JsonProperty("ChangeTime")
    private String changeTime;

    /**
     * 变更备注
     */
    @JsonProperty("Remark")
    @UrlEncode
    private String remark;

    /**
     * 升降级规则ID
     */
    @JsonProperty("GradeChangeRuleID")
    private Long gradeChangeRuleId;

    /**
     * 升降级变更类型：1代表自动升降级，2代表手工调整
     */
    @JsonProperty("GradeChangeType")
    private Integer gradeChangeType;

    /**
     * 触发升级商场ID
     */
    @JsonProperty("TriggerMallID")
    private Long triggerProjectId;

    /**
     * 等级变更记录Id
     */
    @JsonProperty("GradeChangeID")
    private Long gradeChangeId;
    /**
     * 是否发送消息
     */
    @JsonProperty("IsMessageSwitch")
    private Boolean messageSwitch;

    /**
     * 发送时间
     */
    @JsonProperty("SendTime")
    private LocalDateTime sendTime;

    /**
     * 业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
     */
    @JsonProperty("BusinessType")
    private Integer businessType;

    /**
     * 业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
     */
    @JsonProperty("BusinessName")
    @UrlEncode
    private String businessName;

    /**
     * 业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
     */
    @JsonProperty("BusinessParameter")
    @UrlEncode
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

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getBeforeCardTypeId() {
        return beforeCardTypeId;
    }

    public void setBeforeCardTypeId(String beforeCardTypeId) {
        this.beforeCardTypeId = beforeCardTypeId;
    }

    public String getAfterCardTypeId() {
        return afterCardTypeId;
    }

    public void setAfterCardTypeId(String afterCardTypeId) {
        this.afterCardTypeId = afterCardTypeId;
    }

    public int getChangeType() {
        return changeType;
    }

    public void setChangeType(int changeType) {
        this.changeType = changeType;
    }

    public String getChangeTime() {
        return changeTime;
    }

    public void setChangeTime(String changeTime) {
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
}
