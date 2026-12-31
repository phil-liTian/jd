package com.jd.mallcoo.open.api.web.model.coupon.v2.param;

import com.jd.mallcoo.open.api.web.model.coupon.v2.entity.BatchUseByVCodesIn;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 批量核销接口 入参DTO
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class BatchUseByVCodesParam {

    /**
     * 核销方 2：商场 3：商家
     */
    @JsonProperty("Verification")
    private Integer verification;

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
     * 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
     */
    @JsonProperty("IsAllSuccess")
    private Boolean isAllSuccess;

    /**
     * POS机编号【选填】【第三方核销的时候传入的】
     */
    @JsonProperty("PosID")
    private String posID;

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

    /**
     * 订单金额【选填】（门槛金额，如果传入此字段，则在核销有门槛金额的券时会做校验，不符合的无法核销）
     */
    @JsonProperty("OrderAmount")
    private Double orderAmount;

    /**
     * 券码信息集合
     */
    @JsonProperty("UseInfoList")
    private List<BatchUseByVCodesIn> useInfoList;
}
