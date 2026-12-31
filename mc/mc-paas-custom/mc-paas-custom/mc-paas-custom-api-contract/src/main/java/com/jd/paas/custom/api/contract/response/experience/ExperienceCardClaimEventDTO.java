package com.jd.paas.custom.api.contract.response.experience;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.io.Serializable;

/**
 * 体验卡领取事件 DTO
 * 用于通过 RabbitMQ 异步通知下游系统：用户领取了体验卡。
 *
 * 设计说明：
 * - 仅承载下游需要的关键业务字段，避免直接复用聚合实体（ExperienceCardExchange），
 *   以减少对内部领域模型的耦合，方便序列化和契约演进。
 * - 实现 Serializable，避免某些消息序列化器（含可能的回退方案）出错。
 * - 所有日期/时间字段统一使用字符串：避免下游因 jackson 版本差异 / 未启用 JavaTimeModule
 *   反序列化失败，跨语言、跨服务消费更稳定。日期格式约定：
 *     · 仅日期：yyyy-MM-dd
 *     · 日期时间：yyyy-MM-dd HH:mm:ss
 */
@Data
public class ExperienceCardClaimEventDTO implements Serializable {

    private static final long serialVersionUID = 1L;

    @ApiModelProperty(value = "兑换记录ID")
    private long exchangeId;

    @ApiModelProperty(value = "活动ID")
    private long activityId;

    @ApiModelProperty(value = "活动名称")
    private String activityName;

    @ApiModelProperty(value = "项目/商场ID")
    private Long mallId;

    @ApiModelProperty(value = "领取用户ID")
    private Long userId;

    @ApiModelProperty(value = "用户手机号")
    private String userPhone;

    @ApiModelProperty(value = "会员卡类型ID")
    private Long cardTypeId;

    @ApiModelProperty(value = "会员卡名称")
    private String cardName;

    @ApiModelProperty(value = "卡有效开始日期，格式：yyyy-MM-dd")
    private String cardExpiryStart;

    @ApiModelProperty(value = "卡有效结束时间，格式：yyyy-MM-dd HH:mm:ss")
    private String cardExpiryDate;

    @ApiModelProperty(value = "领取时间，格式：yyyy-MM-dd HH:mm:ss")
    private String claimTime;

    @ApiModelProperty(value = "兑换方式：0-口令 1-兑换码")
    private Integer redemptionType;

    @ApiModelProperty(value = "使用的口令或兑换码")
    private String usedCode;
}