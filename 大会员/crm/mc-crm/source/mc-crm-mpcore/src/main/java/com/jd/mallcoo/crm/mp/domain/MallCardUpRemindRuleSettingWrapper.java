package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.mp.contract.response.dto.MemberUpRemindRuleSubDTO;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
public class MallCardUpRemindRuleSettingWrapper {
    /**
     * 会员升降级规则id
     */
    private Long ruleId;

    /**
     * 当前卡等级
     */
    private Long currentMccId;

    /**
     * 当前卡名称
     */
    private String currentMccTitle;

    /**
     * 目标卡等级
     */
    private Long positionMccId;

    /**
     * 目标卡名称
     */
    private String positionMccTitle;

    /**
     * 条件列表
     */
    private List<MemberUpRemindRuleSubDTO> subConditions;

    /**
     * 条件类型，1：或，2：且。
     */
    private int conditionType;


    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }

    public Long getCurrentMccId() {
        return currentMccId;
    }

    public void setCurrentMccId(Long currentMccId) {
        this.currentMccId = currentMccId;
    }

    public String getCurrentMccTitle() {
        return currentMccTitle;
    }

    public void setCurrentMccTitle(String currentMccTitle) {
        this.currentMccTitle = currentMccTitle;
    }

    public Long getPositionMccId() {
        return positionMccId;
    }

    public void setPositionMccId(Long positionMccId) {
        this.positionMccId = positionMccId;
    }

    public String getPositionMccTitle() {
        return positionMccTitle;
    }

    public void setPositionMccTitle(String positionMccTitle) {
        this.positionMccTitle = positionMccTitle;
    }

    public List<MemberUpRemindRuleSubDTO> getSubConditions() {
        return subConditions;
    }

    public void setSubConditions(List<MemberUpRemindRuleSubDTO> subConditions) {
        this.subConditions = subConditions;
    }

    public int getConditionType() {
        return conditionType;
    }

    public void setConditionType(int conditionType) {
        this.conditionType = conditionType;
    }
}
