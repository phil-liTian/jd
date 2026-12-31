package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

@Data
@Schema(description = "邀请历史模型")
public class InvitedHistoryModel {
    /**
     * 每次奖励所需邀请人数
     */
    @JsonProperty("InviteCount")
    @Schema(description = "每次奖励所需邀请人数")
    private Integer inviteCount;

    /**
     * 最大奖励次数
     */
    @JsonProperty("LimitCount")
    @Schema(description = "最大奖励次数")
    private Integer limitCount;

    /**
     * 已奖励次数
     */
    @JsonProperty("RewardCount")
    @Schema(description = "已奖励次数")
    private Long rewardCount;

    @JsonProperty("List")
    @Schema(description = "列表")
    private List<InvitedHistoryItemModel> list;
}