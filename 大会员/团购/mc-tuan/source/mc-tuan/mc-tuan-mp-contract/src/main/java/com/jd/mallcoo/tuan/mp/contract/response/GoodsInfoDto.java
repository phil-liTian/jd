package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.contract.base.BaseDTO;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.math.BigDecimal;
import java.util.Map;

/**
 * 商品信息
 */
@EqualsAndHashCode(callSuper = true)
@Data
public class GoodsInfoDto extends BaseDTO {

    /**
     * 商场编号
     */
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 团购编号
     */
    @JsonProperty("TuanId")
    private long tuanId;

    /**
     * 卡券规则Id
     */
    @JsonProperty("CVRID")
    private long cvrId;

    /**
     * 投放Id
     */
    @JsonProperty("CouponPutId")
    private long couponPutId;

    /**
     * 名字
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 库存比例，相对于团购库存 （暂存1）
     */
    @JsonProperty("StockRatio")
    private int stockRatio;

    /**
     * 卡券类型id
     */
    @JsonProperty("CardVoucherTypeID")
    private int cardVoucherTypeId;

    /**
     * 券单价（分）
     */
    @JsonProperty("CouponAmount")
    private long couponAmount;

    /**
     * 商场抽佣比例（百分比）,计算的抽佣金额，向下取整
     */
    @JsonProperty("MallCommissionRate")
    private BigDecimal mallCommissionRate;

    @JsonProperty("Extended")
    private Map<String, Object> extended;

}