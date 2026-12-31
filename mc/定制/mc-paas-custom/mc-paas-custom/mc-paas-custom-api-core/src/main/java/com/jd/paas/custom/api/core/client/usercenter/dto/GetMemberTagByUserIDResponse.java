package com.jd.paas.custom.api.core.client.usercenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/11/24 10:53
 * @Desc TODO
 */
public class GetMemberTagByUserIDResponse {
    @JsonProperty("MallID")
    private Long mallId;
    @JsonProperty("UserID")
    private Long userId;
    @JsonProperty("MemberTagList")

    private List<MemberTagModel> memberTagList;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public List<MemberTagModel> getMemberTagList() {
        return memberTagList;
    }

    public void setMemberTagList(List<MemberTagModel> memberTagList) {
        this.memberTagList = memberTagList;
    }
}