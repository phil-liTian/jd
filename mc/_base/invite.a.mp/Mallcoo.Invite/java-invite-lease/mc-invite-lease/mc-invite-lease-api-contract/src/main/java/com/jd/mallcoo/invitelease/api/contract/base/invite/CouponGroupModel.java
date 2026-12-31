package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 券组信息
 */
@Data
@Schema(description = "券组信息")
class CouponGroupModel {
    /**
     * ID
     */
    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long iD;

    /**
     * 是否已领取 0:未领取 1:已领取  2:无权限
     */
    @JsonProperty("HasBeen")
    @Schema(description = "是否已领取 0:未领取 1:已领取  2:无权限")
    private Integer hasBeen;

    /**
     * 卡组ID
     */
    @JsonProperty("CardID")
    @Schema(description = "卡组ID")
    private Long cardID;

    /**
     * 券投放渠道 27:积分投放  28:现金投放
     */
    @JsonProperty("CouponChannel")
    @Schema(description = "券投放渠道 27:积分投放  28:现金投放")
    private Long couponChannel;

    /**
     * 券组名称
     */
    @JsonProperty("GroupTitle")
    @Schema(description = "券组名称")
    private String groupTitle;

    /**
     * 券列表
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "券列表")
    private List<CouponInfo> couponInfoList;
}