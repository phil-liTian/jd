package com.jd.mallcoo.open.api.web.model.coupon.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * [券核销接口]返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UseByVCodeModel {

    /**
     * 核销方(1:不用核销 2:商场 3:商家)
     */
    private Integer verification;

    /**
     * 猫酷核销商户ID
     */
    private Long mcShopID;

    /**
     * CRM商户编号
     */
    private String crmShopID;

    /**
     * 开发者商户编号
     */
    private String devShopID;

    /**
     * 核销时间
     */
    private Date operatorTime;

    /**
     * POS机ID【第三方核销的时候传入的】
     */
    private String posid;

    /**
     * 流水号【第三方核销的时候传入的】
     */
    private String tradeSerialNo;

    /**
     * 订单编号【第三方核销的时候传入的】
     */
    private String orderNo;

    /**
     * 第三方核销人名称【第三方核销的时候传入的】
     */
    private String thirdOperator;
}
