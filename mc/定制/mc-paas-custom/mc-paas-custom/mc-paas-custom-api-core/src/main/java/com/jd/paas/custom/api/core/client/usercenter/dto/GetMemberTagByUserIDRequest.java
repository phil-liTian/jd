package com.jd.paas.custom.api.core.client.usercenter.dto;

/**
 * @Author penghaiqing3
 * @Date 2025/11/24 10:52
 * @Desc TODO
 */
public class GetMemberTagByUserIDRequest {
    private Long mallid;
    private Long userId;

    public GetMemberTagByUserIDRequest() {
    }

    public GetMemberTagByUserIDRequest(Long mallid, Long userId) {
        this.mallid = mallid;
        this.userId = userId;
    }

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