package com.jd.mallcoo.custom.core.client.medal.dto;

import java.util.List;

public class GetUserMissionListRequest {
    /**
     * 商场id
     */
    private Long mallId;
    /**
     * 任务id
     */
    private List<Long> missionIds;
    /**
     * 用户id
     */
    private Long userId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public List<Long> getMissionIds() {
        return missionIds;
    }

    public void setMissionIds(List<Long> missionIds) {
        this.missionIds = missionIds;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
