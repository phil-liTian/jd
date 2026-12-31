package com.jd.mallcoo.cardvoucher.dto.v1.openapi.param;

import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCancelVerifi;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * [撤销核销接口]参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "撤销核销接口参数")
public class CancelUseParam extends com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 待撤销券集合[必填]
     */
    @Schema(description = "待撤销券集合[必填]")
    @JsonProperty("CouponInfoList")
    private List<CouponInfoCancelVerifi> couponInfoList;

    /**
     * 是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置
     */
    @Schema(description = "是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置")
    @JsonProperty("IsAllowCouponConfig")
    private Boolean isAllowCouponConfig;

    /**
     * 变更人ID[必填]
     */
    @Schema(description = "变更人ID[必填]")
    @JsonProperty("ChangePeopleID")
    private Long changePeopleID;

    /**
     * 变更人[必填]
     */
    @Schema(description = "变更人[必填]")
    @JsonProperty("ChangePeople")
    private String changePeople;

    /**
     * 变更平台[必填]
     *
     * <p>枚举类型: CouponChangePlatform</p>
     */
    @Schema(description = "变更平台[必填]")
    @JsonProperty("ChangePlatform")
    private Integer changePlatform;

    public CancelUseParam() {
        this.couponInfoList = new ArrayList<>();
        this.isAllowCouponConfig = false;
    }
}
