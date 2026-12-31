package com.jd.mallcoo.cardvoucher.dto.v2.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 开放平台 批量核销卡券接口
 */
@Data
@Schema(description = "开放平台 批量核销卡券接口")
public class BatchUseCouponModel {

    /**
     * 猫酷核销商户ID
     */
    @JsonProperty("McShopID")
    @Schema(description = "猫酷核销商户ID")
    private Long mcShopID;

    /**
     * CRM商户编号
     */
    @JsonProperty("CrmShopID")
    @Schema(description = "CRM商户编号")
    private String crmShopID;

    /**
     * 开发者商户编号
     */
    @JsonProperty("DevShopID")
    @Schema(description = "开发者商户编号")
    private String devShopID;

    /**
     * POS机编号
     */
    @JsonProperty("POSID")
    @Schema(description = "POS机编号")
    private String posid;

    /**
     * 流水号
     */
    @JsonProperty("TradeSerialNo")
    @Schema(description = "流水号")
    private String tradeSerialNo;

    /**
     * 订单编号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单编号")
    private String orderNo;

    /**
     * 第三方核销人名称
     */
    @JsonProperty("ThirdOperator")
    @Schema(description = "第三方核销人名称")
    private String thirdOperator;

    /**
     * 核销详情集合
     */
    @JsonProperty("UseInfoList")
    @Schema(description = "核销详情集合")
    private List<BatchUseCoupon_Out> useInfoList;
}
