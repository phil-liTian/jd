package com.jd.mallcoo.mp.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 小票二维码DTO
 */
@Data
@Schema(description = "小票二维码")
public class SmallTicketQrCodeDTO {

    @Schema(description = "ID", example = "1")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "场景名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "投放点类型")
    @JsonProperty("DPType")
    private Integer dpType;

    @Schema(description = "投放点类型描述")
    @JsonProperty("DPTypeDesc")
    private String dpTypeDesc;

    @Schema(description = "失效时间")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    @Schema(description = "回复消息类型")
    @JsonProperty("MessageType")
    private Integer messageType;

    @Schema(description = "回复消息类型描述")
    @JsonProperty("MessageTypeDesc")
    private String messageTypeDesc;

    @Schema(description = "跳转小程序")
    @JsonProperty("JumpApplet")
    private String jumpApplet;

    @Schema(description = "第三方小程序AppID")
    @JsonProperty("ThirdAppID")
    private String thirdAppID;

    @Schema(description = "回复标题")
    @JsonProperty("ReplyTitle")
    private String replyTitle;

    @Schema(description = "回复摘要")
    @JsonProperty("ReplyDesc")
    private String replyDesc;

    @Schema(description = "回复封面")
    @JsonProperty("ReplyImg")
    private String replyImg;

    @Schema(description = "跳转类型")
    @JsonProperty("JumpType")
    private Integer jumpType;

    @Schema(description = "跳转类型描述")
    @JsonProperty("JumpTypeDesc")
    private String jumpTypeDesc;

    @Schema(description = "第三方ID")
    @JsonProperty("ThirdPartyID")
    private String thirdPartyID;

    @Schema(description = "第三方名称")
    @JsonProperty("ThirdPartyName")
    private String thirdPartyName;

    @Schema(description = "游戏类型")
    @JsonProperty("ThirdPartyTypeID")
    private Integer thirdPartyTypeID;

    @Schema(description = "游戏抽奖地址")
    @JsonProperty("ThirdPartyUrl")
    private String thirdPartyUrl;

    @Schema(description = "卡券类型")
    @JsonProperty("CardType")
    private Integer cardType;

    @Schema(description = "卡券类型描述")
    @JsonProperty("CardTypeDesc")
    private String cardTypeDesc;

    @Schema(description = "跳转链接")
    @JsonProperty("JumpLink")
    private String jumpLink;

    @Schema(description = "积分")
    @JsonProperty("Points")
    private Integer points;

    @Schema(description = "跳转内容[对应跳转类型：优惠、活动]")
    @JsonProperty("JumpContent")
    private JumpContentDTO jumpContent;

    @Schema(description = "小票模板ID")
    @JsonProperty("SmallTicketTemplateID")
    private Long smallTicketTemplateID;

    @Schema(description = "纸张模板ID")
    @JsonProperty("PaperTemplateID")
    private Long paperTemplateID;

    @Schema(description = "投放ID")
    @JsonProperty("PutInCouponManageID")
    private Long putInCouponManageID;

    @Schema(description = "投放库存总数")
    @JsonProperty("StoreCount")
    private Integer storeCount;

    @Schema(description = "每人最多领取次数")
    @JsonProperty("EPCount")
    private Integer epCount;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "状态")
    @JsonProperty("State")
    private Integer state;

    @Schema(description = "状态描述")
    @JsonProperty("StateDesc")
    private String stateDesc;

    @Schema(description = "模板内容")
    @JsonProperty("TemplateContent")
    private TemplateContentDTO templateContent;
}