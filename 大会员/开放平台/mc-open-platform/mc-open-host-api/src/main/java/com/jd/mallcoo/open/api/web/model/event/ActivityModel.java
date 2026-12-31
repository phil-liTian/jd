package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 活动模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ActivityModel {
    /**
     * 活动ID
     */
    private Long activityID;

    /**
     * 活动名称
     */
    private String name;

    /**
     * 副标题
     */
    private String subTitle;

    /**
     * 活动图片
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
     * 展示开始时间
     */
    private Date showStartTime;

    /**
     * 展示结束时间
     */
    private Date showEndTime;

    /**
     * 状态
     */
    private Integer state;

    /**
     * 活动分类ID
     */
    private Long activityCategoryID;

    /**
     * 活动子分类ID
     */
    private Long activitySubCategoryID;

    /**
     * 排序
     */
    private Integer rank;

    /**
     * 创建时间
     */
    private Date createTime;
}
