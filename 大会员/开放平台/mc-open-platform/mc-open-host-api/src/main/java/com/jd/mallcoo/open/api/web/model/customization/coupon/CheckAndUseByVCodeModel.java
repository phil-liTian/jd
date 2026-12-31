package com.jd.mallcoo.open.api.web.model.customization.coupon;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 通过券码检查并核销返回模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CheckAndUseByVCodeModel {

    /**
     * 券ID
     */
    private Long couponID;

    /**
     * 券名称
     */
    private String couponName;

    /**
     * 券类型
     */
    private Integer couponType;

    /**
     * 使用状态
     */
    private Integer useState;

    /**
     * 核销方
     */
    private Integer verification;

    /**
     * 开发者商户ID
     */
    private String devShopID;

    /**
     * CRM商户ID
     */
    private String crmShopID;

    /**
     * 猫酷商户ID
     */
    private Long mcShopID;

    /**
     * POS机ID
     */
    private String posID;

    /**
     * 订单号
     */
    private String orderNo;

    /**
     * 第三方操作员
     */
    private String thirdOperator;

    /**
     * 交易流水号
     */
    private String tradeSerialNo;

    /**
     * 操作时间
     */
    private String operatorTime;
}
