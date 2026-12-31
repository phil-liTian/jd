package com.jd.mallcoo.mp.mp.contract.request.gift;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 礼品保存请求
 */
@Data
@Schema(description = "礼品保存请求")
public class GiftSaveRequest {

    /**
     * 礼品ID（新增时为null）
     */
    @Schema(description = "礼品ID")
    private Long id;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 礼品名称
     */
    @Schema(description = "礼品名称")
    private String name;

    /**
     * 礼品描述
     */
    @Schema(description = "礼品描述")
    private String description;

    /**
     * 分类ID
     */
    @Schema(description = "分类ID")
    private Long categoryID;

    /**
     * 库存数量
     */
    @Schema(description = "库存数量")
    private Integer stockCount;

    /**
     * 所需积分
     */
    @Schema(description = "所需积分")
    private BigDecimal bonus;

    /**
     * 需支付金额
     */
    @Schema(description = "需支付金额")
    private BigDecimal payMoney;

    /**
     * 支付方式
     */
    @Schema(description = "支付方式")
    private Integer payType;

    /**
     * 物流方式
     */
    @Schema(description = "物流方式")
    private Integer expressType;

    /**
     * 礼品图片
     */
    @Schema(description = "礼品图片")
    private String image;

    /**
     * 状态
     */
    @Schema(description = "状态")
    private Integer status;
}
