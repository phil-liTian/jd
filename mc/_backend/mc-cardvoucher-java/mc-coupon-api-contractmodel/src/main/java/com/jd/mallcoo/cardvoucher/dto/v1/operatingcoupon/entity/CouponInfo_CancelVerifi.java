package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 券核销撤销（进行核销撤销的券的结果），返回
 */
@Data
@Schema(description = "券核销撤销（进行核销撤销的券的结果），返回")
public class CouponInfo_CancelVerifi implements Serializable {

    private static final long serialVersionUID = 1L;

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
     * 券ID
     */
    @JsonProperty("CVIID")
    @Schema(description = "券ID")
    private Long cviid;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrID;

    /**
     * 操作是否成功
     */
    @JsonProperty("IsSuccess")
    @Schema(description = "操作是否成功")
    private Boolean isSuccess;

    /**
     * 撤销核销次数
     */
    @JsonProperty("CancelCount")
    @Schema(description = "撤销核销次数")
    private Long cancelCount;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 类型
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

    public CouponInfo_CancelVerifi() {
        this.code = 1;
        this.msg = "Success";
    }
}
