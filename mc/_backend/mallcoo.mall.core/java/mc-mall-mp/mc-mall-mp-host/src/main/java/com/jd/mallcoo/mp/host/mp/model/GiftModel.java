package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 礼品模型
 */
@Data
@Schema(description = "礼品模型")
public class GiftModel {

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
     * 库存
     */
    @JsonProperty("StockCount")
    @Schema(description = "库存")
    private Integer stockCount;

    /**
     * 归属分类
     */
    @JsonProperty("GiftCategoryName")
    @Schema(description = "归属分类")
    private String giftCategoryName;

    /**
     * 库存来源
     */
    @JsonProperty("GiftTypeName")
    @Schema(description = "库存来源")
    private String giftTypeName;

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
    @JsonProperty("ExpressTypeName")
    @Schema(description = "物流方式")
    private String expressTypeName;

    /**
     * 状态
     *
     * <p>枚举类型: GiftStatus</p>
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
}
