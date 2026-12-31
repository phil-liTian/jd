package com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券信息【核销撤销接口专用】【返回结果】
 */
@Data
@Schema(description = "券信息【核销撤销接口专用】【返回结果】")
public class CouponInfoCancelVerificationModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 操作是否成功
     */
    @JsonProperty("IsSuccess")
    @Schema(description = "操作是否成功")
    private Boolean isSuccess;

    /**
     * 类型
     *
     * <p>枚举类型: Code</p>
     */
    @JsonProperty("Code")
    @Schema(description = "类型")
    private Integer code;

    /**
     * 操作描述
     */
    @JsonProperty("Msg")
    @Schema(description = "操作描述")
    private String msg;
}
