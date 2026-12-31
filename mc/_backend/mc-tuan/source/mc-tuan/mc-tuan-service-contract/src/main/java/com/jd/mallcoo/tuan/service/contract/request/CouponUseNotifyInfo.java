package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券核销消息队列通知实体
 */
@Data
public class CouponUseNotifyInfo {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallId;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private Long userId;

    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    private Long couponId;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    private Long cvrId;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 卡券类型
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 券投放渠道枚举
     */
    @JsonProperty("ChannelEnumValue")
    private Integer channelEnumValue;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    private Integer verification;

    /**
     * 核销来源（1:猫管家 2：后台 3：口令核销 4 系统）
     */
    @JsonProperty("VerificationSource")
    private Integer verificationSource;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    private LocalDateTime operatorTime;

    /**
     * 核销商户ID
     */
    @JsonProperty("OperatorShopID")
    private Long operatorShopId;

    /**
     * 核销商户名称
     */
    @JsonProperty("OperatorShopName")
    private String operatorShopName;

    /**
     * 核销商场ID
     */
    @JsonProperty("OperatorMallID")
    private Long operatorMallId;

    /**
     * 核销商场名称
     */
    @JsonProperty("OperatorMallName")
    private String operatorMallName;

    /**
     * 核销人名称
     */
    @JsonProperty("OperatorName")
    private String operatorName;

    /**
     * 第三方ID【一级渠道ID】
     */
    @JsonProperty("ThirdPartyID")
    private String thirdPartyId;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    @JsonProperty("ThirdPartyItemID")
    private String thirdPartyItemId;

    /**
     * 事务ID【三级渠道ID】
     */
    @JsonProperty("BussinessID")
    private String bussinessId;

    /**
     * 追踪ID【四级渠道ID】
     */
    @JsonProperty("TraceID")
    private String traceId;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    private Long picmId;

    /**
     * 投放ID加密值（与开放平台一致）
     */
    @JsonProperty("PICMIDEncrypt")
    private String picmIdEncrypt;

    /**
     * 发券时间
     */
    @JsonProperty("SendTime")
    private LocalDateTime sendTime;
}
