package com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 券发放成功后的消息通知
 */
@Data
@Schema(description = "券发放成功后的消息通知")
public class SendNotifyInfo {

    /**
     * 商场ID
     *
     * @deprecated V2 已废弃，改用 SendNodeID（发放方节点ID）
     */
    @Deprecated
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private long mallID;

    /**
     * 发放方节点ID（取自 CardVoucherInfoV2.SendNodeID）
     */
    @JsonProperty("SendNodeID")
    @Schema(description = "发放方节点ID")
    private long sendNodeID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private long userID;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private long cardVoucherRuleID;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 券平台类别（Mc.CouponCenter.Enum.PlatformType枚举）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别（Mc.CouponCenter.Enum.PlatformType枚举）")
    private int platformType;

    /**
     * 发放时间
     */
    @JsonProperty("SendTime")
    @Schema(description = "发放时间")
    private LocalDateTime sendTime;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    @Schema(description = "卡券名称")
    private String name;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private int type;

    /**
     * 券投放渠道枚举
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("ChannelEnumValue")
    @Schema(description = "券投放渠道枚举")
    private int channelEnumValue;

    /**
     * 第三方ID【一级渠道ID】
     */
    @JsonProperty("ThirdPartyID")
    @Schema(description = "第三方ID【一级渠道ID】")
    private String thirdPartyID;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    @JsonProperty("ThirdPartyItemID")
    @Schema(description = "第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】")
    private String thirdPartyItemID;

    /**
     * 事务ID【三级渠道ID】
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID【三级渠道ID】")
    private String bussinessID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @JsonProperty("TraceID")
    @Schema(description = "追踪ID【四级渠道ID】")
    private String traceID;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    private LocalDateTime overdueTime;

    /**
     * 券码
     * 注：仅第三方券有值，券码与券包展示逻辑一致
     * 20220711 应产品需求调整，所有券都有值
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private double singleCosts;

    /**
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴")
    private double subsidy;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private boolean isThirdVCode;

}
