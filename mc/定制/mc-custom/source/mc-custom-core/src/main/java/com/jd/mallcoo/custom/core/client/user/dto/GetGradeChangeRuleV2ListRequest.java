package com.jd.mallcoo.custom.core.client.user.dto;

public class GetGradeChangeRuleV2ListRequest {
    public Long MallID;
    public Long UserID;

    public GetGradeChangeRuleV2ListRequest() {
    }

    public GetGradeChangeRuleV2ListRequest(Long mallID, Long userID) {
        MallID = mallID;
        UserID = userID;
    }

    public GetGradeChangeRuleV2ListRequest(Long mallID) {
        MallID = mallID;
        UserID = 0L;
    }
}