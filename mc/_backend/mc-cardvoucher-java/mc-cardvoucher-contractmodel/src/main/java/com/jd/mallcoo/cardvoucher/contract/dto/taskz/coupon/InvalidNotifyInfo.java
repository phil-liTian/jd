package com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券作废消息通知DTO
 */
@Data
public class InvalidNotifyInfo {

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
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 券平台类别（Mc.CouponCenter.Enum.PlatformType枚举）
     *
     * <p>枚举类型: PlatformType</p>
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别")
    private Integer platformType;

    /**
     * 券投放渠道枚举
     *
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("ChannelEnumValue")
    @Schema(description = "券投放渠道枚举")
    private Integer channelEnumValue;

    /**
     * 作废时间
     */
    @JsonProperty("InvalidTime")
    @Schema(description = "作废时间")
    private LocalDateTime invalidTime;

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
