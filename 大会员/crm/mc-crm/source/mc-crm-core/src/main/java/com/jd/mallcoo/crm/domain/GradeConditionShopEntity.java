package com.jd.mallcoo.crm.domain;

public class GradeConditionShopEntity  {
    /**
     * 主键
     */

    private Long id;

    /**
     * 集团ID from group id
     */
    private Long groupId;

    /**
     * 会员池ID
     */
    private Long memberPoolId;

    /**
     * 升降级规则ID from gradechangerule id
     */
    private Long gradeChangeRuleId;

    /**
     * 升降级规则条件ID from grade_condition id
     */
    private Long gradeConditionId;

    /**
     * 商户表ID from shop id
     */
    private Long shopId;

    /**
     * 项目ID
     */
    private Long projectId;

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

    public Long getGradeChangeRuleId() {
        return gradeChangeRuleId;
    }

    public void setGradeChangeRuleId(Long gradeChangeRuleId) {
        this.gradeChangeRuleId = gradeChangeRuleId;
    }

    public Long getGradeConditionId() {
        return gradeConditionId;
    }

    public void setGradeConditionId(Long gradeConditionId) {
        this.gradeConditionId = gradeConditionId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
