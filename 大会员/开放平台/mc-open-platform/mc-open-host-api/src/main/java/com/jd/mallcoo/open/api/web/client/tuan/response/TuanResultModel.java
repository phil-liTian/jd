package com.jd.mallcoo.open.api.web.client.tuan.response;

import lombok.Data;

import java.math.BigDecimal;
import java.util.Date;

/**
 * 团购结果模型
 */
@Data
public class TuanResultModel {
    /**
     * 团购ID
     */
    private Long id;

    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 名称
     */
    private String name;

    /**
     * 类型
     */
    private Integer type;

    /**
     * 分类Id
     */
    private Long categoryId;

    /**
     * 市场价
     */
    private BigDecimal marketPrice;

    /**
     * 团购价
     */
    private BigDecimal price;

    /**
     * 库存
     */
    private Integer stock;

    /**
     * 有效开始时间
     */
    private Date beginTime;

    /**
     * 有效结束时间
     */
    private Date endTime;

    /**
     * 大图
     */
    private String bigImage;

    /**
     * 小图
     */
    private String smallImage;

    /**
     * 已购买人数
     */
    private Integer saled;
}