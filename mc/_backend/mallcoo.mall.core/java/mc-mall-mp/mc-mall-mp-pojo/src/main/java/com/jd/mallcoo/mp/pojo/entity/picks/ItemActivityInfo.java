package com.jd.mallcoo.mp.pojo.entity.picks;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 图片信息
 */
@Data
public class ItemActivityInfo {

    /**
     * 目标也类型
     */
    @Field("TargetPageType")
    private Integer targetPageType;

    /**
     * 活动类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 活动类型下属的分类ID
     */
    @Field("CategoryID")
    private Long categoryID;

    /**
     * 活动类型下属的分类名称
     */
    @Field("CategoryName")
    private String categoryName;

    /**
     * 活动类型下属的分类ID(二级分类)
     */
    @Field("SubCategoryID")
    private Long subCategoryID;

    /**
     * 活动类型下属的分类名称(二级分类)
     */
    @Field("SubCategoryName")
    private String subCategoryName;

    /**
     * 活动ID
     */
    @Field("ActivityID")
    private Long activityID;

    /**
     * 活动名称
     */
    @Field("ActivityName")
    private String activityName;

    /**
     * 是否显示标题（活动名称）
     */
    @Field("IsDisplayName")
    private Boolean isDisplayName;

    /**
     * 是否显示正文
     */
    @Field("IsDisplayContent")
    private Boolean isDisplayContent;

    /**
     * 图片
     */
    @Field("Photo")
    private String photo;

    /**
     * 图标（宽）
     */
    @Field("Width")
    private Integer width;

    /**
     * 图标（长）
     */
    @Field("Height")
    private Integer height;

    /**
     * 链接地址
     */
    @Field("Url")
    private String url;

    /**
     * 开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 简介
     */
    @Field("Content")
    private String content;

    /**
     * 备注
     */
    @Field("Remark")
    private String remark;
}