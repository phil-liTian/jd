package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 卡券系统配置
 */
@Data
@Schema(description = "卡券系统配置")
public class CouponConfigModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 是否启用微信券体系
     */
    @JsonProperty("IsWXCoupon")
    @Schema(description = "是否启用微信券体系")
    private Boolean isWXCoupon;

    /**
     * 是否强制关注微信公众号(IsWXAttentionPublicNumber)
     */
    @JsonProperty("IsWXAPN")
    @Schema(description = "是否强制关注微信公众号(IsWXAttentionPublicNumber)")
    private Boolean isWXAPN;

    /**
     * 是否需要校验使用者手机
     */
    @JsonProperty("IsVerifyPhone")
    @Schema(description = "是否需要校验使用者手机")
    private Boolean isVerifyPhone;

    /**
     * 是否开启口令验证
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证")
    private Boolean isPwdForVerify;

    /**
     * 商场核销口令
     */
    @JsonProperty("Password")
    @Schema(description = "商场核销口令")
    private String password;

    /**
     * 是否允许撤销核销
     */
    @JsonProperty("IsAllowCancelRecord")
    @Schema(description = "是否允许撤销核销")
    private Boolean isAllowCancelRecord;

    /**
     * 券核销之后多少小时之内能撤销核销（默认24小时）
     */
    @JsonProperty("AllowRevokeHours")
    @Schema(description = "券核销之后多少小时之内能撤销核销（默认24小时）")
    private Integer allowRevokeHours;

    /**
     * 允许撤销核销次数（0代表无上限）
     */
    @JsonProperty("AllowRevokeCount")
    @Schema(description = "允许撤销核销次数（0代表无上限）")
    private Integer allowRevokeCount;

    /**
     * 券类型集合
     */
    @JsonProperty("TypeList")
    @Schema(description = "券类型集合")
    private List<Integer> typeList;

    public CouponConfigModel() {
        typeList = new ArrayList<>();
    }
}
