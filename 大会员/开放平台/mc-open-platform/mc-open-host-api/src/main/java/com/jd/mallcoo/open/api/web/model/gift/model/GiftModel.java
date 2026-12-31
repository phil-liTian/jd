package com.jd.mallcoo.open.api.web.model.gift.model;

import lombok.Data;
import java.math.BigDecimal;
import java.util.Date;

/**
 * 礼品模型
 */
@Data
public class GiftModel {
    /**
     * 礼品ID
     */
    private Long giftID;

    /**
     * 礼品名称
     */
    private String name;

    /**
     * 礼品分类ID
     */
    private Long giftCategoryID;

    /**
     * 礼品图片
     */
    private String photo;

    /**
     * 缩略图
     */
    private String thumbnail;

    /**
     * 排序
     */
    private Integer rank;

    /**
     * 货币类型
     */
    private Integer currencyType;

    /**
     * 货币值
     */
    private BigDecimal currencyValue;

    /**
     * 库存
     */
    private Integer stock;

    /**
     * 上架时间
     */
    private Date onlineTime;

    /**
     * 下架时间
     */
    private Date offlineTime;

    /**
     * 支付类型
     */
    private Integer payType;

    /**
     * 支付金额
     */
    private BigDecimal payMoney;
}
