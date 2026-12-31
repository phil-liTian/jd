package com.jd.mallcoo.custom.mp.contract.base;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.dto.comm.SaveTemplateModuleRequest;

import java.io.Serializable;

public class LinkConfig implements Serializable,ICustomValidate {
    /// <summary>
    /// ID
    /// </summary>
    private String ID ;
    private Long MallID ;
    private Integer CmsType ;
    private String Url ;
    private Integer OptionType ;
    private String OptionTypeName ;
    private Integer OptionLevel1 ;
    private String optionLevel1Name ;
    private Integer OptionLevel2 ;
    private String OptionLevel2Name ;
    private String CategoryID ;
    private String SubCategoryID ;
    private Long RefID ;
    private String RefName ;
    private String JsEvent ;
    private String CategoryValue ;
    private SaveTemplateModuleRequest.Miniprogram Miniprogram ;
    private String ResDesc;

    @Override
    public String validate() {
        if(StrUtil.isBlank(Url)){
            return "链接不能为空";
        }
        return null;
    }

    @JsonProperty("ResDesc")
    public String getResDesc() {
        return ResDesc;
    }

    public void setResDesc(String resDesc) {
        ResDesc = resDesc;
    }

    @JsonProperty("ID")
    public String getID() {
        return ID;
    }

    public void setID(String ID) {
        this.ID = ID;
    }

    @JsonProperty("MallID")
    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long MallID) {
        this. MallID = MallID;
    }

    @JsonProperty("CmsType")
    public Integer getCmsType() {
        return CmsType;
    }

    public void setCmsType(Integer cmsType) {
        CmsType = cmsType;
    }

    @JsonProperty("Url")
    public String getUrl() {
        return Url;
    }

    public void setUrl(String url) {
        Url = url;
    }

    @JsonProperty("OptionType")
    public Integer getOptionType() {
        return OptionType;
    }

    public void setOptionType(Integer optionType) {
        OptionType = optionType;
    }

    @JsonProperty("OptionTypeName")
    public String getOptionTypeName() {
        return OptionTypeName;
    }

    public void setOptionTypeName(String optionTypeName) {
        OptionTypeName = optionTypeName;
    }

    @JsonProperty("OptionLevel1")
    public Integer getOptionLevel1() {
        return OptionLevel1;
    }

    public void setOptionLevel1(Integer optionLevel1) {
        OptionLevel1 = optionLevel1;
    }

    @JsonProperty("optionLevel1Name")
    public String getOptionLevel1Name() {
        return optionLevel1Name;
    }

    public void setOptionLevel1Name(String optionLevel1Name) {
        this.optionLevel1Name = optionLevel1Name;
    }

    @JsonProperty("OptionLevel2")
    public Integer getOptionLevel2() {
        return OptionLevel2;
    }

    public void setOptionLevel2(Integer optionLevel2) {
        OptionLevel2 = optionLevel2;
    }

    @JsonProperty("OptionLevel2Name")
    public String getOptionLevel2Name() {
        return OptionLevel2Name;
    }

    public void setOptionLevel2Name(String optionLevel2Name) {
        OptionLevel2Name = optionLevel2Name;
    }

    @JsonProperty("CategoryID")
    public String getCategoryID() {
        return CategoryID;
    }

    public void setCategoryID(String categoryID) {
        CategoryID = categoryID;
    }

    @JsonProperty("SubCategoryID")
    public String getSubCategoryID() {
        return SubCategoryID;
    }

    public void setSubCategoryID(String subCategoryID) {
        SubCategoryID = subCategoryID;
    }

    @JsonProperty("RefID")
    public Long getRefID() {
        return RefID;
    }

    public void setRefID(Long refID) {
        RefID = refID;
    }

    @JsonProperty("RefName")
    public String getRefName() {
        return RefName;
    }

    public void setRefName(String refName) {
        RefName = refName;
    }

    @JsonProperty("JsEvent")
    public String getJsEvent() {
        return JsEvent;
    }

    public void setJsEvent(String jsEvent) {
        JsEvent = jsEvent;
    }

    @JsonProperty("CategoryValue")
    public String getCategoryValue() {
        return CategoryValue;
    }

    public void setCategoryValue(String categoryValue) {
        CategoryValue = categoryValue;
    }

    @JsonProperty("Miniprogram")
    public SaveTemplateModuleRequest.Miniprogram getMiniprogram() {
        return Miniprogram;
    }

    public void setMiniprogram(SaveTemplateModuleRequest.Miniprogram miniprogram) {
        Miniprogram = miniprogram;
    }
}