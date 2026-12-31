package com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 小票二维码V2 DTO
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "小票二维码")
public class SmallTicketQrCodeDTOV2 {

    @Schema(description = "ID", example = "1")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "场景名称")
    private String name;

    @Schema(description = "投放点类型")
    private Integer dpType;

    @Schema(description = "投放点类型描述")
    private String dpTypeDesc;

    @Schema(description = "失效时间")
    private LocalDateTime endTime;

    @Schema(description = "回复消息类型")
    private Integer messageType;

    @Schema(description = "回复消息类型描述")
    private String messageTypeDesc;

    @Schema(description = "跳转小程序")
    private String jumpApplet;

    @Schema(description = "第三方小程序AppID")
    private String thirdAppId;

    @Schema(description = "回复标题")
    private String replyTitle;

    @Schema(description = "回复摘要")
    private String replyDesc;

    @Schema(description = "回复封面")
    private String replyImg;

    @Schema(description = "跳转类型")
    private Integer jumpType;

    @Schema(description = "跳转类型描述")
    private String jumpTypeDesc;

    @Schema(description = "第三方ID")
    private String thirdPartyId;

    @Schema(description = "第三方名称")
    private String thirdPartyName;

    @Schema(description = "游戏类型")
    private Integer thirdPartyTypeId;

    @Schema(description = "游戏抽奖地址")
    private String thirdPartyUrl;

    @Schema(description = "卡券类型")
    private Integer cardType;

    @Schema(description = "卡券类型描述")
    private String cardTypeDesc;

    @Schema(description = "跳转链接")
    private String jumpLink;

    @Schema(description = "积分")
    private Integer points;

    @Schema(description = "跳转内容[对应跳转类型：优惠、活动]")
    private JumpContentDTOV2 jumpContent;

    @Schema(description = "小票模板ID")
    private Long smallTicketTemplateId;

    @Schema(description = "纸张模板ID")
    private Long paperTemplateId;

    @Schema(description = "投放ID")
    private Long putInCouponManageId;

    @Schema(description = "投放库存总数")
    private Integer storeCount;

    @Schema(description = "每人最多领取次数")
    private Integer epCount;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "状态")
    private Integer state;

    @Schema(description = "状态描述")
    private String stateDesc;

    @Schema(description = "模板内容")
    private TemplateContentDTOV2 templateContent;

    @Schema(description = "投放点列表")
    private List<DeliveryPointDTOV2> pointList;

    @Schema(description = "是否已下载")
    private Boolean isDownLoad;
}
