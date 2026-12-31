package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "邀请记录请求")
public class InvitingRecordRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uID;

    @JsonProperty("InviteNo")
    @Schema(description = "邀请编号")
    private String inviteNo;

    public String getSearchKey() {
        return "mid:" + mallID + ",uid:" + uID;
    }
}