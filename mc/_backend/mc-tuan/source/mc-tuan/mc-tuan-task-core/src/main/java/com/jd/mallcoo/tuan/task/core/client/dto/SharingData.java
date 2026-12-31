package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 分账信息
 */
@Data
public class SharingData {

    /**
     * 分账方商户ID
     */
    @JsonProperty("SubMchId")
    private String subMchId;

    /**
     * 分账方分账金额
     */
    @JsonProperty("Amount")
    private BigDecimal amount;

    /**
     * 分账描述
     */
    @JsonProperty("Description")
    private String description;

    /**
     * 分账类型
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 分帐方商户Id
     */
    @JsonProperty("MchId")
    private long mchId;

    /**
     * 商户ID，支持通过shopid自动定位到商户号
     */
    @JsonProperty("ShopId")
    private long shopId;

    /**
     * 分账业务订单号，如果传入需要分账，如果业务需要关心分账结构，请务必传，否则随机生成
     */
    @JsonProperty("ShareOrderNo")
    private String shareOrderNo;
}
