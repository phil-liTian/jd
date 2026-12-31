package com.jd.mallcoo.custom.mp.contract.response.receipt;

import io.swagger.annotations.ApiModelProperty;

public class ReceiptPlanListResponse {

    /**
     *项目id
     */
    private long projectID;
    /**
     *计划id
     */
    private long planID;

    /**
     *计划名称
     */
    private String planName;

    /**
     *发送事件
     */
    private String sendEvent;

    /**
     * 事件规则
     * 客服人员选择的小票活动对应的营销计划，若配置了“单笔每满 ” 营销规则
     *
     * 则此处显示营销计划中的每满营销规则，否则不可见
     */

    @ApiModelProperty(value = "影响规则【单笔满{100}元】")
    private String eventRuleValue;

    /**
     *开始时间
     */
    private String startTime;

    /**
     *结束时间
     */
    private String endTime;

    /**
     *状态
     */
    private Integer status;

    /**
     * 是否有汇总条件
     */
    private Boolean hasSumCondition;

    public String getEventRuleValue() {
        return eventRuleValue;
    }

    public void setEventRuleValue(String eventRuleValue) {
        this.eventRuleValue = eventRuleValue;
    }

    public long getProjectID() {
        return projectID;
    }

    public void setProjectID(long projectID) {
        this.projectID = projectID;
    }

    public long getPlanID() {
        return planID;
    }

    public void setPlanID(long planID) {
        this.planID = planID;
    }

    public String getPlanName() {
        return planName;
    }

    public void setPlanName(String planName) {
        this.planName = planName;
    }

    public String getSendEvent() {
        return sendEvent;
    }

    public void setSendEvent(String sendEvent) {
        this.sendEvent = sendEvent;
    }

    public String getStartTime() {
        return startTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public String getEndTime() {
        return endTime;
    }

    public void setEndTime(String endTime) {
        this.endTime = endTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Boolean getHasSumCondition() {
        return hasSumCondition;
    }

    public void setHasSumCondition(Boolean hasSumCondition) {
        this.hasSumCondition = hasSumCondition;
    }
}
