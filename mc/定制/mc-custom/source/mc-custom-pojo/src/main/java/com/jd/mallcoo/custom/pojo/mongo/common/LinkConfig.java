package com.jd.mallcoo.custom.pojo.mongo.common;

import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 链接配置
 */
public class LinkConfig  implements Serializable {
    /// <summary>
    /// ID
    /// </summary>
    @Field(value = "ID")
    private String ID ;
    @Field(value = "MallID")
    private Long MallID ;
    @Field(value = "CmsType")
    private Integer CmsType ;
    @Field(value = "Url")
    private String Url ;
    @Field(value = "OptionType")
    private Integer OptionType ;
    @Field(value = "OptionTypeName")
    private String OptionTypeName ;
    @Field(value = "OptionLevel1")
    private Integer OptionLevel1 ;
    @Field(value = "optionLevel1Name")
    private String optionLevel1Name ;
    @Field(value = "OptionLevel2")
    private Integer OptionLevel2 ;
    @Field(value = "OptionLevel2Name")
    private String OptionLevel2Name ;
    @Field(value = "CategoryID")
    private String CategoryID ;
    @Field(value = "SubCategoryID")
    private String SubCategoryID ;
    @Field(value = "RefID")
    private Long RefID ;
    @Field(value = "RefName")
    private String RefName ;
    @Field(value = "JsEvent")
    private String JsEvent ;
    @Field(value = "CategoryValue")
    private String CategoryValue ;
    @Field(value = "Miniprogram")
    private Miniprogram Miniprogram ;
    @Field(value = "ResDesc")
    private String ResDesc;

    public String getResDesc() {
        return ResDesc;
    }

    public void setResDesc(String resDesc) {
        ResDesc = resDesc;
    }

    public String getID() {
        return ID;
    }

    public void setID(String ID) {
        this.ID = ID;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public Integer getCmsType() {
        return CmsType;
    }

    public void setCmsType(Integer cmsType) {
        CmsType = cmsType;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String url) {
        Url = url;
    }

    public Integer getOptionType() {
        return OptionType;
    }

    public void setOptionType(Integer optionType) {
        OptionType = optionType;
    }

    public String getOptionTypeName() {
        return OptionTypeName;
    }

    public void setOptionTypeName(String optionTypeName) {
        OptionTypeName = optionTypeName;
    }

    public Integer getOptionLevel1() {
        return OptionLevel1;
    }

    public void setOptionLevel1(Integer optionLevel1) {
        OptionLevel1 = optionLevel1;
    }

    public String getOptionLevel1Name() {
        return optionLevel1Name;
    }

    public void setOptionLevel1Name(String optionLevel1Name) {
        this.optionLevel1Name = optionLevel1Name;
    }

    public Integer getOptionLevel2() {
        return OptionLevel2;
    }

    public void setOptionLevel2(Integer optionLevel2) {
        OptionLevel2 = optionLevel2;
    }

    public String getOptionLevel2Name() {
        return OptionLevel2Name;
    }

    public void setOptionLevel2Name(String optionLevel2Name) {
        OptionLevel2Name = optionLevel2Name;
    }

    public String getCategoryID() {
        return CategoryID;
    }

    public void setCategoryID(String categoryID) {
        CategoryID = categoryID;
    }

    public String getSubCategoryID() {
        return SubCategoryID;
    }

    public void setSubCategoryID(String subCategoryID) {
        SubCategoryID = subCategoryID;
    }

    public Long getRefID() {
        return RefID;
    }

    public void setRefID(Long refID) {
        RefID = refID;
    }

    public String getRefName() {
        return RefName;
    }

    public void setRefName(String refName) {
        RefName = refName;
    }

    public String getJsEvent() {
        return JsEvent;
    }

    public void setJsEvent(String jsEvent) {
        JsEvent = jsEvent;
    }

    public String getCategoryValue() {
        return CategoryValue;
    }

    public void setCategoryValue(String categoryValue) {
        CategoryValue = categoryValue;
    }

    public LinkConfig.Miniprogram getMiniprogram() {
        return Miniprogram;
    }

    public void setMiniprogram(LinkConfig.Miniprogram miniprogram) {
        Miniprogram = miniprogram;
    }

    public static class Miniprogram implements Serializable
    {
        @Field(value = "AppID")
        private String AppID ;
        @Field(value = "Path")
        private String Path;
        @Field(value = "ExtraData")
        private String ExtraData ;

        public String getAppID() {
            return AppID;
        }

        public void setAppID(String appID) {
            AppID = appID;
        }

        public String getPath() {
            return Path;
        }

        public void setPath(String path) {
            Path = path;
        }

        public String getExtraData() {
            return ExtraData;
        }

        public void setExtraData(String extraData) {
            ExtraData = extraData;
        }
    }
}
