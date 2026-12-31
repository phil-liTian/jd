package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 写入授权登录ID
 */
@Data
@Schema(description = "写入授权登录ID")
public class AuthApplyRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("ActivityID")
    @Schema(description = "邀新活动ID")
    private Long activityID;

    @JsonProperty("AuthApplyId")
    @Schema(description = "订阅授权的Id")
    private String authApplyId;

    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uID;

    public String getSearchKey() {
        return "mid:" + mallID + ";activity:" + activityID;
    }
}