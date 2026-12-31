package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.pojo.GradeCondition;

import java.util.List;

public class GradeChangeRuleUPEntity {


    /**
     * 规则ID
     */
    private Long ruleId;

    /**
     * 集团ID from group id
     */
    private Long groupId;

    /**
     * 业务池ID from businesspool id
     */
    private Long businessPoolId;

    /**
     * 当前卡等级
     */
    private Long currentMccId;

    /**
     * 目标卡等级
     */
    private Long positionMccId;



    /**
     * 当前卡等级（Level）
     */
    private int currentCardLevel;

    /**
     * 目标卡等级
     */
    private int positionCardLevel;

    /**
     * 升降级规则条件
     */
    private List<GradeConditionUPEntity> gradeConditions;



    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }
    public int getPositionCardLevel() {
        return positionCardLevel;
    }

    public void setPositionCardLevel(int positionCardLevel) {
        this.positionCardLevel = positionCardLevel;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }
    public Long getBusinessPoolId() {
        return businessPoolId;
    }

    public void setBusinessPoolId(Long businessPoolId) {
        this.businessPoolId = businessPoolId;
    }

    public Long getCurrentMccId() {
        return currentMccId;
    }

    public void setCurrentMccId(Long currentMccId) {
        this.currentMccId = currentMccId;
    }
    public Long getPositionMccId() {
        return positionMccId;
    }

    public void setPositionMccId(Long positionMccId) {
        this.positionMccId = positionMccId;
    }

    public int getCurrentCardLevel() {
        return currentCardLevel;
    }

    public void setCurrentCardLevel(int currentCardLevel) {
        this.currentCardLevel = currentCardLevel;
    }

    public List<GradeConditionUPEntity> getGradeConditions() {
        return gradeConditions;
    }

    public void setGradeConditions(List<GradeConditionUPEntity> gradeConditions) {
        this.gradeConditions = gradeConditions;
    }

}
