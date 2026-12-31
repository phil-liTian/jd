package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "邀请历史项模型")
public class InvitedHistoryItemModel {
    @JsonProperty("InviteNo")
    @Schema(description = "邀请编号")
    private String inviteNo;

    @JsonProperty("Name")
    @Schema(description = "姓名")
    private String name;

    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    @JsonProperty("DateTime")
    @Schema(description = "日期时间")
    private String dateTime;

    @JsonProperty("RewardStatus")
    @Schema(description = "奖励状态")
    private Integer rewardStatus;

    /**
     * 邀新记录状态
     */
    @JsonProperty("RecordStatus")
    @Schema(description = "邀新记录状态")
    private Integer recordStatus;
}