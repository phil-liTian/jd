package com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券撤销核销消息队列通知实体
 */
@Data
@Schema(description = "券撤销核销消息队列通知实体")
public class UseCancelNotifyInfo {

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
     * 券ID
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID")
    private Long couponID;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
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
     * 撤销核销时间
     */
    @JsonProperty("UseCancelTime")
    @Schema(description = "撤销核销时间")
    private LocalDateTime useCancelTime;

    /**
     * 撤销核销次数
     */
    @JsonProperty("CancelCount")
    @Schema(description = "撤销核销次数")
    private Integer cancelCount;

    /**
     * 使用状态（单券状态）
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
     * <p>枚举类型: CancelType</p>
     */
    @JsonProperty("CancelTypeList")
    @Schema(description = "撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）")
    private List<Integer> cancelTypeList;

    /**
     * 撤销核销原因描述
     */
    @JsonProperty("CancelDesc")
    @Schema(description = "撤销核销原因描述")
    private String cancelDesc;

    /**
     * 操作人名称
     */
    @JsonProperty("OperatorName")
    @Schema(description = "操作人名称")
    private String operatorName;
}
