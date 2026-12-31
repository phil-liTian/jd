package com.jd.mallcoo.custom.core.client.medal.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 获取用户勋章详情请求参数
 */
public class GetUserMedalRequest {

    /**
     * 勋章ID
     */
    @JsonProperty("id")
    private long id;

    /**
     * 勋章状态
     */
    @JsonProperty("status")
    private int status;

    /**
     * 用户ID
     */
    @JsonProperty("userid")
    private long userId;

    public GetUserMedalRequest() {
    }

    public GetUserMedalRequest(long id, int status, long userId) {
        this.id = id;
        this.status = status;
        this.userId = userId;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}