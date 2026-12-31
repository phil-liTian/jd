package com.jd.mallcoo.mp.common.client.gift.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;

/**
 * 礼品模型
 * 对应 C#: GiftModel
 */
@Data
@Accessors(chain = true)
public class GiftModel {

    /**
     * 编号
     */
    private Long id;

    /**
     * 名称
     */
    private String name;

    /**
     * 库存
     */
    private Integer stockCount;

    /**
     * 归属分类
     */
    private String giftCategoryName;

    /**
     * 库存来源
     */
    private String giftTypeName;

    /**
     * 支付方式
     */
    private String payTypeName;

    /**
     * 所需积分
     */
    private BigDecimal bonus;

    /**
     * 需支付金额
     */
    private BigDecimal payMoney;

    /**
     * 物流方式
     */
    private String expressTypeName;

    /**
     * 状态
     */
    private Integer status;

    /**
     * 状态名称
     */
    private String statusName;
}
