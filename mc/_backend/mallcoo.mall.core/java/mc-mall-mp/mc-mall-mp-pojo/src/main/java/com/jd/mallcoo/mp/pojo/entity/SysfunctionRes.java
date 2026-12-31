package com.jd.mallcoo.mp.pojo.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 系统功能资源实体
 * 系统功能组件共用实体，使用系统功能组件的功能仅记录Sysfunction的ID即可。
 */
@Data
@Document(collection = "SysfunctionRes")
public class SysfunctionRes implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    @JsonProperty("ID")
    private Long id;

    @Override
    public Long getId() {
        return id;
    }

    @Override
    public void setId(Long id) {
        this.id = id;
    }

    @Field("Name")
    @JsonProperty("Name")
    private String name;

    @Field("Code")
    @JsonProperty("Code")
    private String code;

    @Field("MallID")
    @JsonProperty("MallID")
    private Long mallID;

    @Field("Type")
    @JsonProperty("Type")
    private Integer type;

    @Field("Status")
    @JsonProperty("Status")
    private Integer status;

    @Field("CreateTime")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Field("UpdateTime")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 系统功能的内容类型：自定义链接或系统功能sysfunc
     */
    @Field("CmsType")
    @JsonProperty("CmsType")
    private Integer cmsType;

    /**
     * 自定义链接
     */
    @Field("Url")
    @JsonProperty("Url")
    private String url;

    /**
     * 最终所选的系统功能类型
     */
    @Field("OptionType")
    @JsonProperty("OptionType")
    private Integer optionType;

    /**
     * 一级选项
     */
    @Field("OptionLevel1")
    @JsonProperty("OptionLevel1")
    private Integer optionLevel1;

    /**
     * 二级选项
     */
    @Field("OptionLevel2")
    @JsonProperty("OptionLevel2")
    private Integer optionLevel2;

    /**
     * 自定义分类ID(一级)
     */
    @Field("CategoryID")
    @JsonProperty("CategoryID")
    private Long categoryID;

    /**
     * 自定义分类(一级)名称
     */
    @Field("CategoryName")
    @JsonProperty("CategoryName")
    private String categoryName;

    /**
     * 自定义分类ID(二级)
     */
    @Field("SubCategoryID")
    @JsonProperty("SubCategoryID")
    private Long subCategoryID;

    /**
     * 自定义分类(二级)名称
     */
    @Field("SubCategoryName")
    @JsonProperty("SubCategoryName")
    private String subCategoryName;

    /**
     * 详情ID
     */
    @Field("RefID")
    @JsonProperty("RefID")
    private Long refID;

    /**
     * 详情名称
     */
    @Field("RefName")
    @JsonProperty("RefName")
    private String refName;

    /**
     * 系统功能类型(Type)为js事件时的具体事件
     */
    @Field("JsEvent")
    @JsonProperty("JsEvent")
    private Integer jsEvent;

    /**
     * 系统功能结果描述
     */
    @Field("ResDesc")
    @JsonProperty("ResDesc")
    private String resDesc;

    /**
     * 用途
     */
    @Field("Usage")
    @JsonProperty("Usage")
    private Integer usage;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    /**
     * 描述信息
     */
    @Field("Remarks")
    @JsonProperty("Remarks")
    private String remarks;

    /**
     * 小程序配置
     */
    @Field("Miniprogram")
    @JsonProperty("Miniprogram")
    private SysfunctionResMiniprogram miniprogram;

    /**
     * 自定义链接列表
     */
    @Field("CustomizeUrls")
    @JsonProperty("CustomizeUrls")
    private List<CustomizeUrl> customizeUrls;

    // Getter and Setter methods for compatibility
    public Integer getCmsType() {
        return cmsType;
    }

    public void setCmsType(Integer cmsType) {
        this.cmsType = cmsType;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public Integer getOptionType() {
        return optionType;
    }

    public void setOptionType(Integer optionType) {
        this.optionType = optionType;
    }

    public Long getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Long categoryID) {
        this.categoryID = categoryID;
    }

    public Long getCategoryId() {
        return categoryID;
    }

    public void setCategoryId(Long categoryID) {
        this.categoryID = categoryID;
    }

    public Long getSubCategoryID() {
        return subCategoryID;
    }

    public void setSubCategoryID(Long subCategoryID) {
        this.subCategoryID = subCategoryID;
    }

    public Long getSubCategoryId() {
        return subCategoryID;
    }

    public void setSubCategoryId(Long subCategoryID) {
        this.subCategoryID = subCategoryID;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public String getSubCategoryName() {
        return subCategoryName;
    }

    public void setSubCategoryName(String subCategoryName) {
        this.subCategoryName = subCategoryName;
    }

    public Long getRefID() {
        return refID;
    }

    public void setRefID(Long refID) {
        this.refID = refID;
    }

    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
    }

    public String getResDesc() {
        return resDesc;
    }

    public void setResDesc(String resDesc) {
        this.resDesc = resDesc;
    }

    public Integer getPublishState() {
        return publishState;
    }

    public void setPublishState(Integer publishState) {
        this.publishState = publishState;
    }

    public Long getCreatorID() {
        return null;
    }

    public void setCreatorID(Long creatorID) {
    }

    public String getCreator() {
        return null;
    }

    public void setCreator(String creator) {
    }

    public Long getUpdatorID() {
        return null;
    }

    public void setUpdatorID(Long updatorID) {
    }

    public String getUpdator() {
        return null;
    }

    public void setUpdator(String updator) {
    }

    public SysfunctionResMiniprogram getMiniprogram() {
        return miniprogram;
    }

    public void setMiniprogram(SysfunctionResMiniprogram miniprogram) {
        this.miniprogram = miniprogram;
    }

    public List<CustomizeUrl> getCustomizeUrls() {
        return customizeUrls;
    }

    public void setCustomizeUrls(List<CustomizeUrl> customizeUrls) {
        this.customizeUrls = customizeUrls;
    }
}
