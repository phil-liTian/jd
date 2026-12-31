package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class GetMemberTagByUserIDResponse {
    @JsonProperty("MallID")
    private Long mallId;
    @JsonProperty("UserID")
    private Long userId;
    @JsonProperty("MemberTagList")

    private List<MemberTag> memberTagList;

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

    public List<MemberTag> getMemberTagList() {
        return memberTagList;
    }

    public void setMemberTagList(List<MemberTag> memberTagList) {
        this.memberTagList = memberTagList;
    }
}
