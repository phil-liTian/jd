package com.jd.mallcoo.custom.mpcore.client.imssend3.dto;

import java.util.List;

/**
 * 事件规则
 */
public class EventRuleDTO {

    /**
     * 发送事件条件组
     */
    private SendEventConditionGroupDTO sendEventConditionGroup;

    /**
     * 事件规则过滤器操作
     */
    private Integer eventRuleFiltersOp;

    /**
     * 事件规则过滤器列表
     */
    private List<EventRuleFilterDTO> eventRuleFilters;

    public SendEventConditionGroupDTO getSendEventConditionGroup() {
        return sendEventConditionGroup;
    }

    public void setSendEventConditionGroup(SendEventConditionGroupDTO sendEventConditionGroup) {
        this.sendEventConditionGroup = sendEventConditionGroup;
    }

    public Integer getEventRuleFiltersOp() {
        return eventRuleFiltersOp;
    }

    public void setEventRuleFiltersOp(Integer eventRuleFiltersOp) {
        this.eventRuleFiltersOp = eventRuleFiltersOp;
    }

    public List<EventRuleFilterDTO> getEventRuleFilters() {
        return eventRuleFilters;
    }

    public void setEventRuleFilters(List<EventRuleFilterDTO> eventRuleFilters) {
        this.eventRuleFilters = eventRuleFilters;
    }
}