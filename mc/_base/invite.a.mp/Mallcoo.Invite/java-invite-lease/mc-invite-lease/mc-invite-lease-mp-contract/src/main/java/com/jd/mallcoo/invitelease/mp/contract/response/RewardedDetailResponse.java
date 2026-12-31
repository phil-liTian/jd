package com.jd.mallcoo.invitelease.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "奖励详情响应")
public class RewardedDetailResponse {

    @Schema(description = "邀请记录详情")
    @JsonProperty("Record")
    private InvitingRecordDto record;

    @Schema(description = "邀请活动详情")
    @JsonProperty("Activity")
    private InvitingActivityDto activity;

    @Schema(description = "邀请奖励记录")
    @JsonProperty("RewardLogs")
    private List<InvitingRewardLogDto> rewardLogs;
}
