package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;

public class UserProjectEntity {

    private Long id;

    private Long groupId;
    /**
     * 手机号
     */
    private String mobile;

    /**
     * 项目ID from project id
     */
    private Long projectId;

    private BigDecimal bonus;

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    private Integer bizStatus;
    /**
     * 积分池ID from businesspool id
     */
    private Long bonusPoolId;
    /**
     * 会员池ID
     */
    private Long memberPoolId;
}
