package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "MonthCarSync")
public class MonthCarSync extends BaseMallIdEntity {
    @Field(value = "MallName")
    private String mallName;
    @Field(value = "WYCarOwnerInfo")
    private WYCarOwnerInfo wyCarOwnerInfo;

    @Field(value = "TargetMallId")
    private Long targetMallId;
    @Field(value = "TargetMallName")
    private String targetMallName;

    @Field(value = "FormId")
    private String formId;

    /**
     * 生效日期
     */
    @Field(value = "EffectiveDate")
    private LocalDateTime effectiveDate;

    /**
     * 失效日期
     */
    @Field(value = "InvalidDate")
    private LocalDateTime invalidDate;

    /**
     * 用户组ID
     */
    @Field(value = "UserGroupId")
    private Long userGroupId;

    /**
     * 用户组
     */
    @Field(value = "UserGroup")
    private String userGroup;

    /**
     * 包月规则ID
     */
    @Field(value = "MonthlyRuleId")
    private Long monthlyRuleId;

    /**
     * 包月规则
     */
    @Field(value = "MonthlyRule")
    private String monthlyRule;
    @Field(value = "SyncResult")
    private Boolean syncResult;
    @Field(value = "SyncMsg")
    private String syncMsg;

    public String getSyncMsg() {
        return syncMsg;
    }

    public void setSyncMsg(String syncMsg) {
        this.syncMsg = syncMsg;
    }

    public LocalDateTime getEffectiveDate() {
        return effectiveDate;
    }

    public void setEffectiveDate(LocalDateTime effectiveDate) {
        this.effectiveDate = effectiveDate;
    }

    public LocalDateTime getInvalidDate() {
        return invalidDate;
    }

    public void setInvalidDate(LocalDateTime invalidDate) {
        this.invalidDate = invalidDate;
    }

    public Boolean getSyncResult() {
        return syncResult;
    }

    public void setSyncResult(Boolean syncResult) {
        this.syncResult = syncResult;
    }

    public Long getUserGroupId() {
        return userGroupId;
    }

    public void setUserGroupId(Long userGroupId) {
        this.userGroupId = userGroupId;
    }

    public String getUserGroup() {
        return userGroup;
    }

    public void setUserGroup(String userGroup) {
        this.userGroup = userGroup;
    }

    public Long getMonthlyRuleId() {
        return monthlyRuleId;
    }

    public void setMonthlyRuleId(Long monthlyRuleId) {
        this.monthlyRuleId = monthlyRuleId;
    }

    public String getMonthlyRule() {
        return monthlyRule;
    }

    public void setMonthlyRule(String monthlyRule) {
        this.monthlyRule = monthlyRule;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public WYCarOwnerInfo getWyCarOwnerInfo() {
        return wyCarOwnerInfo;
    }

    public void setWyCarOwnerInfo(WYCarOwnerInfo wyCarOwnerInfo) {
        this.wyCarOwnerInfo = wyCarOwnerInfo;
    }

    public Long getTargetMallId() {
        return targetMallId;
    }

    public void setTargetMallId(Long targetMallId) {
        this.targetMallId = targetMallId;
    }

    public String getTargetMallName() {
        return targetMallName;
    }

    public void setTargetMallName(String targetMallName) {
        this.targetMallName = targetMallName;
    }
}
