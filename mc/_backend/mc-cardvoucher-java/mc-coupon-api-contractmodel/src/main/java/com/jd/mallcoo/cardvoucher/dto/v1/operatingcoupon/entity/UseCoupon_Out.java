package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;

/**
 * 核销详情[券核销接口]【输出】
 */
@Data
@Schema(description = "核销详情[券核销接口]【输出】")
public class UseCoupon_Out implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrID;

    /**
     * 券模板编号
     */
    @JsonProperty("CVRNo")
    @Schema(description = "券模板编号")
    private String cvrNo;

    /**
     * 核销商户ID【已废弃，改用 NodeID；值同 NodeID】
     */
    @Deprecated
    @JsonProperty("UseShopID")
    @Schema(description = "【已废弃】核销商户ID，改用 NodeID；值同 NodeID")
    private Long useShopID;

    /**
     * 核销商户名称【已废弃，改用 NodeName；值同 NodeName】
     */
    @Deprecated
    @JsonProperty("UseShopName")
    @Schema(description = "【已废弃】核销商户名称，改用 NodeName；值同 NodeName")
    private String useShopName;

    /**
     * 核销人ID
     */
    @JsonProperty("OperatorID")
    @Schema(description = "核销人ID")
    private Long operatorID;

    /**
     * 核销人名称
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称")
    private String operatorName;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;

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
     * 第三方核销人
     */
    @JsonProperty("ThirdOperator")
    @Schema(description = "第三方核销人")
    private String thirdOperator;

    /**
     * 订单金额
     */
    @JsonProperty("OrderAmount")
    @Schema(description = "订单金额")
    private BigDecimal orderAmount;

    /**
     * 核销结果代码
     */
    @JsonProperty("Code")
    @Schema(description = "核销结果代码")
    private Integer code;

    /**
     * 核销结果描述
     */
    @JsonProperty("CodeMsg")
    @Schema(description = "核销结果描述")
    private String codeMsg;

    /**
     * 使用状态（单券状态）
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private int useState;

    /**
     * 一级核销渠道ID【选填】
     */
    @Schema(description = "一级核销渠道ID【选填】")
    @JsonProperty("UseChannelID1")
    private String useChannelID1;

    /**
     * 二级核销渠道ID【选填】
     */
    @Schema(description = "二级核销渠道ID【选填】")
    @JsonProperty("UseChannelID2")
    private String useChannelID2;

    /**
     * 三级核销渠道ID【选填】
     */
    @Schema(description = "三级核销渠道ID【选填】")
    @JsonProperty("UseChannelID3")
    private String useChannelID3;

    /**
     * 四级核销渠道ID【选填】
     */
    @Schema(description = "四级核销渠道ID【选填】")
    @JsonProperty("UseChannelID4")
    private String useChannelID4;

    /**
     * 核销方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @Schema(description = "核销方节点类型（OrgNodeType枚举）")
    @JsonProperty("UseNodeType")
    private int useNodeType;

    /**
     * 核销方节点ID
     */
    @Schema(description = "核销方节点ID")
    @JsonProperty("UseNodeID")
    private long useNodeId;

    /**
     * 核销方节点名
     */
    @Schema(description = "核销方节点名")
    @JsonProperty("UseNodeName")
    private String useNodeName;
}
