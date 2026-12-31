package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "邀请奖励记录请求")
public class InviteRewardRecordRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uID;

    @JsonProperty("ActivityID")
    @Schema(description = "活动ID")
    private Long activityID;

    @JsonProperty("Type")
    @Schema(description = "奖励类型")
    private Integer type;

    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小")
    private Integer pageSize;

    public String getSearchKey() {
        return "mid:" + mallID + ",uid:" + uID;
    }
}