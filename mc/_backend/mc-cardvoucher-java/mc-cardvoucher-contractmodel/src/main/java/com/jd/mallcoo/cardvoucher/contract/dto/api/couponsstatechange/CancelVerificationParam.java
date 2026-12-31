package com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.ArrayList;
import java.util.List;

/**
 * [取消核销接口]参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class CancelVerificationParam extends BaseParam {

    /**
     * 待撤销券集合[必填]
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "待撤销券集合[必填]")
    private List<CouponInfoCancelVerificationParam> couponInfoList;

    /**
     * 是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置
     */
    @JsonProperty("IsAllowCouponConfig")
    @Schema(description = "是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置")
    private Boolean isAllowCouponConfig;

    /**
     * 变更渠道[必填]
     *
     * <p>枚举类型: CouponChangeChannel</p>
     */
    @JsonProperty("ChangeChannel")
    @Schema(description = "变更渠道[必填]")
    private Integer changeChannel;

    /**
     * 变更人ID[必填]
     */
    @JsonProperty("ChangePeopleID")
    @Schema(description = "变更人ID[必填]")
    private Long changePeopleID;

    /**
     * 变更人[必填]
     */
    @JsonProperty("ChangePeople")
    @Schema(description = "变更人[必填]")
    private String changePeople;

    /**
     * 变更平台[必填]
     *
     * <p>枚举类型: CouponChangePlatform</p>
     */
    @JsonProperty("ChangePlatform")
    @Schema(description = "变更平台[必填]")
    private Integer changePlatform;

    public CancelVerificationParam() {
        this.couponInfoList = new ArrayList<>();
        this.isAllowCouponConfig = false;
    }
}
