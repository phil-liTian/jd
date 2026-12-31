package com.jd.mallcoo.open.api.web.model.groupon.model;

import lombok.Data;
import java.util.Date;

/**
 * 团购详情模型
 */
@Data
public class GrouponDetailModel {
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
     * 价格
     */
    private Double price;

    /**
     * 市场价
     */
    private Double marketPrice;

    /**
     * 购买上限
     */
    private Integer buyLimit;

    /**
     * 购买下限
     */
    private Integer buyMinLimit;

    /**
     * 已售
     */
    private Integer saled;

    /**
     * 是否可退款
     */
    private Boolean refundable;

    /**
     * 是否需要会员卡
     */
    private Boolean needMallCard;

    /**
     * 会员卡ID列表
     */
    private String mallCardIDs;

    /**
     * 货架状态
     */
    private Integer shelfStatus;

    /**
     * 团购详情
     */
    private String tuanDetail;

    /**
     * 团购说明
     */
    private String tuanReadme;

    /**
     * 团购URL
     */
    private String tuanUrl;

    /**
     * 库存
     */
    private Integer stock;
}
