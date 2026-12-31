package com.jd.mallcoo.mp.mp.contract.response.gift;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 礼品DTO
 */
@Data
@Schema(description = "礼品信息")
public class GiftDto {

    /**
     * 编号
     */
    @JsonProperty("ID")
    @Schema(description = "编号")
    private Long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 描述
     */
    @JsonProperty("Description")
    @Schema(description = "描述")
    private String description;

    /**
     * 库存
     */
    @JsonProperty("StockCount")
    @Schema(description = "库存")
    private Integer stockCount;

    /**
     * 分类ID
     */
    @JsonProperty("CategoryID")
    @Schema(description = "分类ID")
    private Long categoryID;

    /**
     * 归属分类
     */
    @JsonProperty("GiftCategoryName")
    @Schema(description = "归属分类")
    private String giftCategoryName;

    /**
     * 库存来源类型
     */
    @JsonProperty("GiftType")
    @Schema(description = "库存来源类型")
    private Integer giftType;

    /**
     * 库存来源
     */
    @JsonProperty("GiftTypeName")
    @Schema(description = "库存来源")
    private String giftTypeName;

    /**
     * 支付方式
     */
    @JsonProperty("PayType")
    @Schema(description = "支付方式")
    private Integer payType;

    /**
     * 支付方式
     */
    @JsonProperty("PayTypeName")
    @Schema(description = "支付方式")
    private String payTypeName;

    /**
     * 所需积分
     */
    @JsonProperty("Bonus")
    @Schema(description = "所需积分")
    private BigDecimal bonus;

    /**
     * 需支付金额
     */
    @JsonProperty("PayMoney")
    @Schema(description = "需支付金额")
    private BigDecimal payMoney;

    /**
     * 物流方式
     */
    @JsonProperty("ExpressType")
    @Schema(description = "物流方式")
    private Integer expressType;

    /**
     * 物流方式
     */
    @JsonProperty("ExpressTypeName")
    @Schema(description = "物流方式")
    private String expressTypeName;

    /**
     * 礼品图片
     */
    @JsonProperty("Image")
    @Schema(description = "礼品图片")
    private String image;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 状态名称
     */
    @JsonProperty("StatusName")
    @Schema(description = "状态名称")
    private String statusName;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;
}
