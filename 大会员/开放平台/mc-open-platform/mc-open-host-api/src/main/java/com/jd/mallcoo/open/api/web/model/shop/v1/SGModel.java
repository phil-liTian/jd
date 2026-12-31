package com.jd.mallcoo.open.api.web.model.shop.v1;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.math.BigDecimal;
import java.util.Date;

/**
 * 团购模型
 * Shop Groupon Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SGModel {

    /**
     * 团购ID
     */
    private Long grouponID;

    /**
     * 名称
     */
    private String name;

    /**
     * 图片路径
     */
    private String photo;

    /**
     * 团购市场价
     */
    private BigDecimal marketPrice;

    /**
     * 团购实际价格
     */
    private BigDecimal price;

    /**
     * 团购开始时间
     */
    private Date startTime;

    /**
     * 团购结束时间
     */
    private Date endTime;

    /**
     * 剩余库存
     */
    private Integer stock;
}
