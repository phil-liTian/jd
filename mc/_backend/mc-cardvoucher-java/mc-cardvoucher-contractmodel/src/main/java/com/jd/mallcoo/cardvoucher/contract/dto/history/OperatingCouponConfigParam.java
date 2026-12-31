package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

/**
 * 操作卡券系统配置
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class OperatingCouponConfigParam extends BaseParam {

    /**
     * 是否需要校验使用者手机
     */
    @JsonProperty("isVerifyPhone")
    @Schema(description = "是否需要校验使用者手机")
    private Boolean isVerifyPhone;

    /**
     * 是否强制关注微信公众号
     */
    @JsonProperty("isWXAPN")
    @Schema(description = "是否强制关注微信公众号")
    private Boolean isWXAPN;

    /**
     * 是否启用微信券体系
     */
    @JsonProperty("isWXCoupon")
    @Schema(description = "是否启用微信券体系")
    private Boolean isWXCoupon;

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
     * 启用的券类型集合
     */
    @JsonProperty("typeList")
    @Schema(description = "启用的券类型集合")
    private List<Integer> typeList;
}
