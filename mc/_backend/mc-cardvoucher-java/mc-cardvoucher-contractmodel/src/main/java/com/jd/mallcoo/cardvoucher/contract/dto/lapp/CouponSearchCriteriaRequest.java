package com.jd.mallcoo.cardvoucher.contract.dto.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 券详情收索条件
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券详情收索条件")
public class CouponSearchCriteriaRequest extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 平台类型（领取平台）
     * <p>枚举类型: OPType</p>
     */
    @JsonProperty("OPType")
    @Schema(description = "平台类型（领取平台）")
    private Integer opType;

    /**
     * 渠道ID
     */
    @JsonProperty("PutInChannelID")
    @Schema(description = "渠道ID")
    private Long putInChannelID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 领取状态
     * <p>枚举类型: ReceiveState</p>
     */
    @JsonProperty("ReceiveState")
    @Schema(description = "领取状态")
    private Integer receiveState;

    /**
     * 使用状态（单券状态）
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 状态
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private Integer state;

    /**
     * 创建时间[开始]
     */
    @JsonProperty("CreateTimeBegin")
    @Schema(description = "创建时间[开始]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTimeBegin;

    /**
     * 创建时间[结束]
     */
    @JsonProperty("CreateTimeEnd")
    @Schema(description = "创建时间[结束]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTimeEnd;

    /**
     * 核销时间[开始]
     */
    @JsonProperty("OperatorTimeBegin")
    @Schema(description = "核销时间[开始]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeBegin;

    /**
     * 核销时间[结束]
     */
    @JsonProperty("OperatorTimeEnd")
    @Schema(description = "核销时间[结束]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeEnd;

    /**
     * 删除时间[开始]
     */
    @JsonProperty("DelTimeBegin")
    @Schema(description = "删除时间[开始]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime delTimeBegin;

    /**
     * 删除时间[结束]
     */
    @JsonProperty("DelTimeEnd")
    @Schema(description = "删除时间[结束]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime delTimeEnd;

    /**
     * 过期时间[开始]
     */
    @JsonProperty("VerdueTimeBegin")
    @Schema(description = "过期时间[开始]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime verdueTimeBegin;

    /**
     * 过期时间[结束]
     */
    @JsonProperty("VerdueTimeEnd")
    @Schema(description = "过期时间[结束]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime verdueTimeEnd;

    /**
     * 数量
     */
    @JsonProperty("PageSize")
    @Schema(description = "数量")
    private Integer pageSize = 10;

    /**
     * 当前页最小ID[因为是倒序](首页则填写0)
     */
    @JsonProperty("MinID")
    @Schema(description = "当前页最小ID[因为是倒序](首页则填写0)")
    private Long minID = 0L;

    /**
     * 使用状态（单券状态）1：代表正常状态的券 2：代表非正常状态的券
     */
    @JsonProperty("_UseState")
    @Schema(description = "使用状态（单券状态）1：代表正常状态的券 2：代表非正常状态的券")
    private Integer useStateInternal = 0;
}
