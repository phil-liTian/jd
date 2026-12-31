package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2023-02-15
 */
public class GetGradeWhiteListPageParam extends PageParam {
    /**
     * 会员池Id
     */
    private Long memberPoolId;

    /**
     * 会员Id
     */
    private Long memberId;

    /**
     * 开卡项目Id
     */
    private Long projectId;

    /**
     * 标记开始时间
     */
    private LocalDateTime updateTimeStart;

    /**
     * 标记截止时间
     */
    private LocalDateTime updateTimeEnd;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public LocalDateTime getUpdateTimeStart() {
        return updateTimeStart;
    }

    public void setUpdateTimeStart(LocalDateTime updateTimeStart) {
        this.updateTimeStart = updateTimeStart;
    }

    public LocalDateTime getUpdateTimeEnd() {
        return updateTimeEnd;
    }

    public void setUpdateTimeEnd(LocalDateTime updateTimeEnd) {
        this.updateTimeEnd = updateTimeEnd;
    }
}
