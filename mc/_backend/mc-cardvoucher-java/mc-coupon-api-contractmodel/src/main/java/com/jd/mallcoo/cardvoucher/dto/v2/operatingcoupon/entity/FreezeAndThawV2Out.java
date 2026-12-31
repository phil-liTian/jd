package com.jd.mallcoo.cardvoucher.dto.v2.operatingcoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券 冻结/解冻 V2 Entity
 */
@Data
public class FreezeAndThawV2Out {

    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID")
    private Long couponID;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     * <p>枚举值: 0-None, 1-Used, 2-Expire, 3-Normal, 4-Donation, 5-GroupbuyCancel, 6-Abandoned</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 冻结/解冻 状态
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "冻结/解冻 状态")
    private Integer state;

    /**
     * 当前券操作结果
     *
     * <p>枚举类型: APIClientCode</p>
     */
    @JsonProperty("Code")
    @Schema(description = "当前券操作结果")
    private Integer code;

    /**
     * 当前券操作结果描述
     */
    @JsonProperty("Message")
    @Schema(description = "当前券操作结果描述")
    private String message;
}
