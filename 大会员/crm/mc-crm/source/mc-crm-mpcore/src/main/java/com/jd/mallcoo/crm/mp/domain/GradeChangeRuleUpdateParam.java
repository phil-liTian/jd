package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
public class GradeChangeRuleUpdateParam {
    /**
     * 会员升降级规则id
     */
    private Long id;

    /**
     * 集团ID from group id
     */
    private Long groupId;

    /**
     * 会员池ID from businesspool id
     */
    private Long memberPoolId;

    /**
     * 升降级类型
     */
    private Integer gradeType;

    /**
     * 当前卡等级
     */
    private Long currentMccId;

    /**
     * 目标卡等级
     */
    private Long positionMccId;

    /**
     * 条件列表
     */
    private List<GradeConditionParam> conditions;

    /**
     * 条件类型，1代表“或”，2代表“且”
     */
    private Integer conditionType;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Integer getGradeType() {
        return gradeType;
    }

    public void setGradeType(Integer gradeType) {
        this.gradeType = gradeType;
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

    public List<GradeConditionParam> getConditions() {
        return conditions;
    }

    public void setConditions(List<GradeConditionParam> conditions) {
        this.conditions = conditions;
    }

    public Integer getConditionType() {
        return conditionType;
    }

    public void setConditionType(Integer conditionType) {
        this.conditionType = conditionType;
    }
}
