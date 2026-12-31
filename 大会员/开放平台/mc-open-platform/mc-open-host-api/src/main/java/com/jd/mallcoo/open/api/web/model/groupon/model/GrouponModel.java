package com.jd.mallcoo.open.api.web.model.groupon.model;

import lombok.Data;
import java.util.Date;

/**
 * 团购模型
 */
@Data
public class GrouponModel {
    /**
     * 团购ID
     */
    private Long grouponID;

    /**
     * 团购名称
     */
    private String name;

    /**
     * 分类ID
     */
    private Long categoryID;

    /**
     * 类型
     */
    private Integer type;

    /**
     * 是否显示
     */
    private Boolean showable;

    /**
     * 开始时间
     */
    private Date startTime;

    /**
     * 结束时间
     */
    private Date endTime;

    /**
     * 显示开始时间
     */
    private Date showStartTime;

    /**
     * 显示结束时间
     */
    private Date showEndTime;

    /**
     * 大图
     */
    private String bigImage;

    /**
     * 小图
     */
    private String smallImage;

    /**
     * 价格
     */
    private Double price;

    /**
     * 市场价
     */
    private Double marketPrice;

    /**
     * 已售
     */
    private Integer saled;

    /**
     * 是否可退款
     */
    private Boolean refundable;

    /**
     * 货架状态
     */
    private Integer shelfStatus;

    /**
     * 库存
     */
    private Integer stock;
}
