package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class ProjectBasicTotalBonusUpdateParam {

    /**
     * Id主键
     */
    private Long id;
    /**
     * 积分池ID from businesspool id
     */
    private Long businessPoolId;
    /**
     * 更新时间
     */
    private LocalDateTime updateTime;
    /**
     * 剩余可用积分
     */
    private BigDecimal surplusBonus;

    /**
     * 用户ID from user id
     */
    private Long userId;

    /**
     * 会员id from member id
     */
    private Long memberId;

    /**
     * 项目Id
     */
    private Long projectId;

    /**
     * 修改的surplusBonus 值是Inc 还是Set
     */
    private Long isInc;

    public Long getIsInc() {
        return isInc;
    }

    public void setIsInc(Long isInc) {
        this.isInc = isInc;
    }



    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }



    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getBusinessPoolId() {
        return businessPoolId;
    }

    public void setBusinessPoolId(Long businessPoolId) {
        this.businessPoolId = businessPoolId;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public BigDecimal getSurplusBonus() {
        return surplusBonus;
    }

    public void setSurplusBonus(BigDecimal surplusBonus) {
        this.surplusBonus = surplusBonus;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }
}
