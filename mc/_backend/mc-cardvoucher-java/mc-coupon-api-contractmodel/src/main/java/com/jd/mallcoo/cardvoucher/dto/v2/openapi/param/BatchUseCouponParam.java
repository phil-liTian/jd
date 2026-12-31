package com.jd.mallcoo.cardvoucher.dto.v2.openapi.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 开放平台 批量核销卡券接口 入参
 */
@Data
public class BatchUseCouponParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必传】
     */
    private Long mallID;

    /**
     * 核销方【必传】
     */
    private Integer verification;

    /**
     * 猫酷核销商户ID【商户核销三选一】
     */
    private Long mcShopID;

    /**
     * CRM商户编号【商户核销三选一】
     */
    private String crmShopID;

    /**
     * 开发者商户编号【商户核销三选一】
     */
    private String devShopID;

    /**
     * 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
     */
    private Boolean allSuccess;

    /**
     * 核销详情集合【必传】
     */
    private List<BatchUseCouponIn> useInfoList;

    /**
     * 核销人ID【必传】
     */
    private Long operatorID;

    /**
     * 核销人名称【必传】
     */
    private String operatorName;

    /**
     * POS机编号【选填】
     */
    private String posid;

    /**
     * 流水号【选填】
     */
    private String tradeSerialNo;

    /**
     * 订单编号【选填】
     */
    private String orderNo;

    /**
     * 第三方核销人【选填】
     */
    private String thirdOperator;
}
