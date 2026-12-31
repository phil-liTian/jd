package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

/**
 * 电子印章核销 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class ElectronicSealUseParam extends LappBaseParam {

    /**
     * LicenseID【必填】
     */
    @JsonProperty("LicenseID")
    @Schema(description = "LicenseID【必填】")
    private String licenseID;

    /**
     * 电子印章Token【必填】
     */
    @JsonProperty("Token")
    @Schema(description = "电子印章Token【必填】")
    private String token;

    /**
     * 用户UID【选填，有则传入，没有则不传】
     */
    @JsonProperty("UserID")
    @Schema(description = "用户UID【选填，有则传入，没有则不传】")
    private Long userID;

    /**
     * 业务【必填】
     */
    @JsonProperty("Service")
    @Schema(description = "业务【必填】")
    private String service;

    /**
     * 业务节点【必填】
     */
    @JsonProperty("ServiceNode")
    @Schema(description = "业务节点【必填】")
    private String serviceNode;

    /**
     * 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
     */
    @JsonProperty("IsAllSuccess")
    @Schema(description = "是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】")
    private Boolean isAllSuccess;

    /**
     * 核销来源【若不传则认为是"电子印章"】
     *
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("ChangeChannel")
    @Schema(description = "核销来源【若不传则认为是\"电子印章\"】")
    private Integer changeChannel;

    /**
     * 变更平台【必传】
     */
    @JsonProperty("DataSource")
    @Schema(description = "变更平台【必传】")
    private Integer dataSource;

    /**
     * 核销详情集合【必传】
     */
    @JsonProperty("UseInfoList")
    @Schema(description = "核销详情集合【必传】")
    private List<ElectronicSealUseIn> useInfoList;

    /**
     * POS机编号【选填】
     */
    @JsonProperty("POSID")
    @Schema(description = "POS机编号【选填】")
    private String posid;

    /**
     * 流水号【选填】
     */
    @JsonProperty("TradeSerialNo")
    @Schema(description = "流水号【选填】")
    private String tradeSerialNo;

    /**
     * 订单编号【选填】
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单编号【选填】")
    private String orderNo;

    /**
     * 第三方核销人【选填】
     */
    @JsonProperty("ThirdOperator")
    @Schema(description = "第三方核销人【选填】")
    private String thirdOperator;
}
