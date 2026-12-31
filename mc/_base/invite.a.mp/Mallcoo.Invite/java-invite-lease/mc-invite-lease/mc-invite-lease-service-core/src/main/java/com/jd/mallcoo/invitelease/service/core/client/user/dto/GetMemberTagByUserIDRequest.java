package com.jd.mallcoo.invitelease.service.core.client.user.dto;

public class GetMemberTagByUserIDRequest {
    private Long mallid;
    private Long userId;

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
