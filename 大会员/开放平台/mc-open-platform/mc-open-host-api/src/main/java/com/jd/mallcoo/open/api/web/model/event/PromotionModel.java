package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 优惠模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class PromotionModel {
    /**
     * 优惠ID
     */
    private Long promotionID;

    /**
     * 优惠名称
     */
    private String name;

    /**
     * 副标题
     */
    private String subTitle;

    /**
     * 优惠图片
     */
    private String photo;

    /**
     * 开始时间
     */
    private Date startTime;

    /**
     * 结束时间
     */
    private Date endTime;

    /**
     * 状态
     */
    private Integer state;

    /**
     * 优惠分类ID
     */
    private Long promotionCategoryID;

    /**
     * 优惠子分类ID
     */
    private Long promotionSubCategoryID;

    /**
     * 排序
     */
    private Integer rank;

    /**
     * 创建时间
     */
    private Date createTime;
}
