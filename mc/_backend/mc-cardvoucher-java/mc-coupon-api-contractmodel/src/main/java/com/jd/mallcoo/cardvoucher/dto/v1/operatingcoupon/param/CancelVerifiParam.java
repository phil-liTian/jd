package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 券撤销核销 入参
 */
@Data
public class CancelVerifiParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 待撤销券集合[必填]
     */
    private List<CouponInfo_CancelVerifiParam> couponInfoList;

    /**
     * 是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置
     */
    private Boolean isAllowCouponConfig;

    /**
     * 变更渠道[必填]
     */
    private Integer changeChannel;

    /**
     * 变更人ID[必填]
     */
    private Long changePeopleID;

    /**
     * 变更人[必填]
     */
    private String changePeople;

    /**
     * 变更平台[必填]
     */
    private Integer changePlatform;
}
