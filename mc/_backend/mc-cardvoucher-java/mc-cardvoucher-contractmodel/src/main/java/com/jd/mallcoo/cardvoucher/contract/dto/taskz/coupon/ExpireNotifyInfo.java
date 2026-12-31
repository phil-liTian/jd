package com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券过期通知DTO
 */
@Data
@Schema(description = "券过期通知DTO")
public class ExpireNotifyInfo {

    /**
     * 商场ID
     *
     * @deprecated V2 已废弃，改用 SendNodeID（发放方节点ID）
     */
    @Deprecated
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 发放方节点ID（取自 CardVoucherInfoV2.SendNodeID）
     */
    @JsonProperty("SendNodeID")
    @Schema(description = "发放方节点ID")
    private Long sendNodeID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 券ID【冗余，兼容老玩法】
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID【冗余，兼容老玩法】")
    private Long couponID;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 券平台类别（Mc.CouponCenter.Enum.PlatformType枚举）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别（Mc.CouponCenter.Enum.PlatformType枚举）")
    private Integer platformType;

    /**
     * 券投放渠道枚举
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("ChannelEnumValue")
    @Schema(description = "券投放渠道枚举")
    private Integer channelEnumValue;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    private LocalDateTime overdueTime;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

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
    private Integer type;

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
}
