package com.jd.mallcoo.open.api.web.model.coupon.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * [券核销接口]参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UseByVCodeParam {

    /**
     * 核销方 2:商场 3:商家
     */
    @JsonProperty("Verification")
    private Integer verification;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 猫酷核销商户ID【商户核销三选一】
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * CRM商户编号【商户核销三选一】
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 开发者商户编号【商户核销三选一】
     */
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * POS机编号【选填】【第三方核销的时候传入的】
     */
    @JsonProperty("Posid")
    private String posid;

    /**
     * 流水号【选填】【第三方核销的时候传入的】
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 订单编号【选填】【第三方核销的时候传入的】
     */
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 第三方核销人【选填】【第三方核销的时候传入的】
     */
    @JsonProperty("ThirdOperator")
    private String thirdOperator;
}
