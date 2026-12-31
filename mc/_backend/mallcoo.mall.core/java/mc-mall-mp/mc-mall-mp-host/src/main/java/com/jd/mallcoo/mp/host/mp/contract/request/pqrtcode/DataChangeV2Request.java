package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 保存小票数据V2请求
 *
 * <p>功能说明
 * V2版本入参，采用小驼峰命名，JSON请求体提交
 * 包含小票二维码数据及投放点列表
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "保存小票数据V2请求")
public class DataChangeV2Request {

    @Schema(description = "小票二维码数据")
    private Ticket ticket;

    @Schema(description = "投放点列表")
    private List<DeliveryPoint> deliveryPoints;

    /**
     * 小票二维码数据
     */
    @Data
    @Schema(description = "小票二维码数据")
    public static class Ticket {

        @Schema(description = "商场ID")
        private Long mallID;

        @Schema(description = "场景名称")
        private String name;

        @Schema(description = "投放点类型")
        private Integer dpType;

        @Schema(description = "失效时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime endTime;

        @Schema(description = "回复消息类型【1、图文消息；2、小程序卡片；3、小程序文本消息；】")
        private Integer messageType;

        @Schema(description = "跳转小程序")
        private String jumpApplet;

        @Schema(description = "第三方小程序AppID")
        private String thirdAppID;

        @Schema(description = "回复标题")
        private String replyTitle;

        @Schema(description = "回复摘要")
        private String replyDesc;

        @Schema(description = "回复封面")
        private String replyImg;

        @Schema(description = "跳转类型")
        private Integer jumpType;

        @Schema(description = "第三方ID(暂时券与抽奖用到)")
        private String thirdPartyID;

        @Schema(description = "第三方名称")
        private String thirdPartyName;

        @Schema(description = "游戏类型")
        private Integer thirdPartyTypeID;

        @Schema(description = "游戏抽奖地址")
        private String thirdPartyUrl;

        @Schema(description = "卡券类型（选择券时用到）")
        private Integer cardType;

        @Schema(description = "跳转链接[对应跳转类型：外部链接]")
        private String jumpLink;

        @Schema(description = "积分[对应跳转类型：积分领取页面]")
        private Integer points;

        @Schema(description = "跳转内容[对应跳转类型：优惠、活动]")
        private JumpContent jumpContent;

        @Schema(description = "小票模板ID")
        private Long smallTicketTemplateID;

        @Schema(description = "纸张模板ID")
        private Long paperTemplateID;

        @Schema(description = "每人最多领取OR每人抽奖次数")
        private Integer epCount;

        @Schema(description = "模板内容")
        private TemplateContent templateContent;
    }

    /**
     * 投放点数据
     */
    @Data
    @Schema(description = "投放点数据")
    public static class DeliveryPoint {

        @Schema(description = "第三方ID(商户ID、商场ID、其他ID)")
        private String thirdPartyID;

        @Schema(description = "第三方名称(商户名称、商场名称、其他名称)")
        private String thirdPartyName;

        @Schema(description = "投放库存总数")
        private Integer storeCount;
    }

    /**
     * 跳转内容
     */
    @Data
    @Schema(description = "跳转内容")
    public static class JumpContent {

        @Schema(description = "打开类型 1：列表 2：详情")
        private Integer type;

        @Schema(description = "一级分类ID")
        private Integer oneID;

        @Schema(description = "二级分类ID")
        private Integer towID;
    }

    /**
     * 模板内容
     */
    @Data
    @Schema(description = "模板内容")
    public static class TemplateContent {

        @Schema(description = "纸张高宽")
        private TemplateWH paperWH;

        @Schema(description = "二维码高宽")
        private TemplateWH qrScanWH;

        @Schema(description = "Logo高宽")
        private TemplateWH logoScaleWH;

        @Schema(description = "文本输入高宽")
        private TemplateWH textScaleWH;

        @Schema(description = "模版高宽")
        private TemplateWH tempWH;

        @Schema(description = "小票背景")
        private String background;

        @Schema(description = "纸张模版选择")
        private String pageSelected;

        @Schema(description = "模版选择")
        private String tempSelected;

        @Schema(description = "logo高度")
        private Integer logTop;

        @Schema(description = "二维码高度")
        private BigDecimal qrTop;

        @Schema(description = "文本高度")
        private Integer textTop;

        @Schema(description = "模板图片地址")
        private String imgList;

        @Schema(description = "描述集合")
        private String descList;
    }

    /**
     * 模板高宽
     */
    @Data
    @Schema(description = "模板高宽")
    public static class TemplateWH {

        @Schema(description = "宽度")
        private Integer width;

        @Schema(description = "高度")
        private Integer height;
    }
}
