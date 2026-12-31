package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 查询单张券的基本信息入参
 */
@Data
public class QuerySingleCouponParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 卡券信息ID【与VCode二选一】
     */
    private Long cardVoucherInfoID;

    /**
     * 卡券的VCode【与CardVoucherInfoID二选一】
     */
    private String vCode;

    /**
     * 商场ID【必填】
     */
    private Long mallID;

    /**
     * 如果商户券，商户ID必传；如果是商场券，商户ID请传默认值0
     */
    private Long shopID;
}
