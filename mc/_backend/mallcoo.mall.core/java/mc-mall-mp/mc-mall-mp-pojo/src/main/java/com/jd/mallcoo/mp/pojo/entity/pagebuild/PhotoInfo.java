package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 滚动屏图片信息
 * 对应C#: PhotoInfo (定义在 FocusPhotos.cs 中)
 */
@Data
public class PhotoInfo implements ISysfunctionRes {

    public PhotoInfo(){}
    public PhotoInfo(String name,String photo){
        this.name = name;
        this.photo = photo;
    }
    /**
     * 标题
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 封面图片
     */
    @Field("Photo")
    @JsonProperty("Photo")
    private String photo;

    /**
     * 系统功能资源ID
     */
    @Field("SysfunctionResID")
    @JsonProperty("SysfunctionResID")
    private Long sysfunctionResID;

    /**
     * 系统功能结果描述
     */
    @Field("ResDesc")
    @JsonProperty("ResDesc")
    private String resDesc;

    /**
     * URL
     */
    @Field("Url")
    @JsonProperty("Url")
    private String url;

    /**
     * 目标选项
     */
    @Field("TarOption")
    @JsonProperty("TarOption")
    private Integer tarOption;

    /**
     * 跳转后的页面类型
     */
    @Field("TargetPageType")
    @JsonProperty("TargetPageType")
    private Integer targetPageType;

    /**
     * 活动类型
     */
    @Field("Type")
    @JsonProperty("Type")
    private Integer type;

    /**
     * 活动类型下属的分类ID
     */
    @Field("CategoryID")
    @JsonProperty("CategoryID")
    private Long categoryID;

    /**
     * 活动类型下属的分类名称
     */
    @Field("CategoryName")
    @JsonProperty("CategoryName")
    private String categoryName;

    /**
     * 活动类型下属的分类ID(二级分类)
     */
    @Field("SubCategoryID")
    @JsonProperty("SubCategoryID")
    private Long subCategoryID;

    /**
     * 活动类型下属的分类名称(二级分类)
     */
    @Field("SubCategoryName")
    @JsonProperty("SubCategoryName")
    private String subCategoryName;

    /**
     * 活动ID
     */
    @Field("ActivityID")
    @JsonProperty("ActivityID")
    private Long activityID;

    /**
     * 活动名称
     */
    @Field("ActivityName")
    @JsonProperty("ActivityName")
    private String activityName;

    /**
     * 官网首页滚动屏图片
     */
    @Field("PhotoForWeb")
    @JsonProperty("PhotoForWeb")
    private String photoForWeb;

    /**
     * 开始时间
     */
    @Field("StartTime")
    @JsonProperty("StartTime")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @Field("EndTime")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    /**
     * 简介
     */
    @Field("Content")
    @JsonProperty("Content")
    private String content;

    /**
     * 是否需要登录
     */
    @Field("NeedLogin")
    @JsonProperty("NeedLogin")
    private Boolean needLogin;

    /**
     * 排序权重
     */
    @Field("Rank")
    @JsonProperty("Rank")
    private Integer rank;

    /**
     * 下线时间
     */
    @Field("OffLineTime")
    @JsonProperty("OffLineTime")
    private LocalDateTime offLineTime;

    @Override
    public Long getSysfunctionResID() {
        return sysfunctionResID;
    }

    @Override
    public void setSysfunctionResID(Long sysfunctionResID) {
        this.sysfunctionResID = sysfunctionResID;
    }

    @Override
    public String getResDesc() {
        return resDesc;
    }

    @Override
    public String getUrl() {
        return url;
    }

    @Override
    public void setTarOption(Integer o) {
        tarOption = o;
    }
}
