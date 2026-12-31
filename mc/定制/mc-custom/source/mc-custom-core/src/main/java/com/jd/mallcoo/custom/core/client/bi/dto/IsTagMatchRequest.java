package com.jd.mallcoo.custom.core.client.bi.dto;

import java.util.List;

public class IsTagMatchRequest {
    private Long UserID;
    private Long MallID;
    private List<List<String>> Tags;

    public Long getUserID() {
        return UserID;
    }

    public void setUserID(Long userID) {
        UserID = userID;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public List<List<String>> getTags() {
        return Tags;
    }

    public void setTags(List<List<String>> tags) {
        Tags = tags;
    }
}
