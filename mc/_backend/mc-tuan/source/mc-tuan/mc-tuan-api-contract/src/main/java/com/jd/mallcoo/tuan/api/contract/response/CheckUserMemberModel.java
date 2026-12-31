package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class CheckUserMemberModel {
    @JsonProperty("IsMember")
    private boolean isMember;

    @JsonProperty("IsMatchMallCard")
    private boolean isMatchMallCard;

    @JsonProperty("PaidMembersName")
    private String paidMembersName;

    @JsonProperty("IsPaidMembersOnly")
    private boolean isPaidMembersOnly;
}
