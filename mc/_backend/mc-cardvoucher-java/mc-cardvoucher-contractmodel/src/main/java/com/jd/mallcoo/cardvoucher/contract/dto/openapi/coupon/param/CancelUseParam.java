package com.jd.mallcoo.cardvoucher.contract.dto.openapi.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam_NotMallID;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.entity.CancelUseIn;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.ArrayList;
import java.util.List;

/**
 * [撤销核销接口]参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class CancelUseParam extends BaseParam_NotMallID {

    /**
     * 待撤销券集合[必填]
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "待撤销券集合[必填]")
    private List<CancelUseIn> couponInfoList;

    /**
     * 是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置
     */
    @JsonProperty("IsAllowCouponConfig")
    @Schema(description = "是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置")
    private Boolean isAllowCouponConfig;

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

    public CancelUseParam() {
        this.couponInfoList = new ArrayList<>();
        this.isAllowCouponConfig = false;
    }
}
