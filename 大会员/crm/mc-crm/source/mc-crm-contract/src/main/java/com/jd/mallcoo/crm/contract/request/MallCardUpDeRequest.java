package com.jd.mallcoo.crm.contract.request;

import java.time.LocalDateTime;

public class MallCardUpDeRequest {



    private Long memberPoolId;

    /**
     * 会员池ID
     */
    private long bonusPoolId;

    /**
     * 用户ID
     */
    private long userId;

    /**
     * 变更时间
     */
    private LocalDateTime changeDateTime;

    /**
     * 项目ID
     */
    private long projectId;

    /**
     * 项目名称
     */
    private String projectName;

    public long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }
    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }
    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public LocalDateTime getChangeDateTime() {
        return changeDateTime;
    }

    public void setChangeDateTime(LocalDateTime changeDateTime) {
        this.changeDateTime = changeDateTime;
    }

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }
}
