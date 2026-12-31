package com.jd.mallcoo.open.api.web.model.customization.coupon;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 通过券码检查并核销参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CheckAndUseByVCodeParam {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 猫酷商户ID
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * CRM商户ID
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 开发者商户ID
     */
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * 核销方 2:商场 3:商户
     */
    @JsonProperty("Verification")
    private Integer verification;

    /**
     * POS机ID
     */
    @JsonProperty("PosID")
    private String posID;

    /**
     * 交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 第三方操作员
     */
    @JsonProperty("ThirdOperator")
    private String thirdOperator;

    /**
     * 消费金额(代金券需要)
     */
    @JsonProperty("Amount")
    private Double amount;
}
