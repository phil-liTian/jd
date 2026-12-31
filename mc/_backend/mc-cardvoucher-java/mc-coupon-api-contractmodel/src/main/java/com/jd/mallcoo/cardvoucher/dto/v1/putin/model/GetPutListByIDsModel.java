package com.jd.mallcoo.cardvoucher.dto.v1.putin.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 根据投放ID集合，获取对应的投放信息集合 回参
 */
@Data
@Schema(description = "根据投放ID集合，获取对应的投放信息集合 回参")
public class GetPutListByIDsModel {

    /**
     * 投放ID
     */
    @JsonProperty("ID")
    @Schema(description = "投放ID")
    private Long id;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 卡券类型
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private int type;

    /**
     * 投放渠道ID
     */
    @JsonProperty("PutInChannelID")
    @Schema(description = "投放渠道ID")
    private Long putInChannelID;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverGount")
    @Schema(description = "剩余库存")
    private Integer storeOverGount;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    @Schema(description = "每人最多领取数量（输入数字正整数）")
    private Integer epMaxGet;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    @Schema(description = "是否开启每人无限领取")
    private Boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EDMaxGet")
    @Schema(description = "每日最多领取数量（输入数字正整数）")
    private Integer edMaxGet;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    @Schema(description = "是否开启每日无限领取")
    private Boolean isEDMaxGetInfinite;

    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPEDMaxGet")
    @Schema(description = "每人每日最多领取数量（输入数字正整数）")
    private Integer epedMaxGet;

    /**
     * 是否开启每人每日无限领取（加"?"是为了兼容老的数据和操作）
     */
    @JsonProperty("IsEPEDMaxGetInfinite")
    @Schema(description = "是否开启每人每日无限领取（加\"?\"是为了兼容老的数据和操作）")
    private Boolean isEPEDMaxGetInfinite;

    /**
     * 状态
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private int state;
}
