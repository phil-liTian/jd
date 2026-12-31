package com.jd.mallcoo.open.api.web.client.promotion.response;

import lombok.Data;

/**
 * 团购模型
 * SG = Shop Groupon (团购)
 */
@Data
public class SGModel {
    /**
     * ID
     */
    private Long id;

    /**
     * 名称
     */
    private String name;

    /**
     * 图片
     */
    private String photo;

    /**
     * 市场价
     */
    private Double marketPrice;

    /**
     * 价格
     */
    private Double price;
}