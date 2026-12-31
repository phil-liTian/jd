package com.jd.mallcoo.custom.pojo.mongo.common;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 页面模板配置
 */
@Document(collection = "PageModule")
public class PageModule extends BaseMallIdEntity {
    /**
     * 模板id
     */
    @Field(value = "ConfigId")
    private Long configId;
    /**
     * 模块Id
     */
    @Field(value = "ModuleId")
    private String moduleId;
    /**
     * 模块名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 模块包含的元素
     */
    @Field(value = "ElementList")
    private List<Element> elementList;

    @Field(value = "IsShow")
    private Boolean isShow;

    @Field(value = "ShowLink")
    private Boolean showLink;

    @Field(value = "ShowDelEle")
    private Boolean showDelEle;

    @Field(value = "ShowAddEle")
    private Boolean showAddEle;

    @Field(value = "ModuleImg")
    private String moduleImg;

    @Field(value = "Index")
    private Integer index;

    public Integer getIndex() {
        return index;
    }

    public void setIndex(Integer index) {
        this.index = index;
    }

    public String getModuleImg() {
        return moduleImg;
    }

    public void setModuleImg(String moduleImg) {
        this.moduleImg = moduleImg;
    }

    public Boolean getShowAddEle() {
        if(showAddEle==null){
            return true;
        }
        return showAddEle;
    }

    public void setShowAddEle(Boolean showAddEle) {
        this.showAddEle = showAddEle;
    }

    public Boolean getShowDelEle() {
        if(showDelEle==null){
            return true;
        }
        return showDelEle;
    }

    public void setShowDelEle(Boolean showDelEle) {
        this.showDelEle = showDelEle;
    }

    public Boolean getShowLink() {
        if(showLink==null){
            return true;
        }
        return showLink;
    }

    public void setShowLink(Boolean showLink) {
        this.showLink = showLink;
    }

    public Boolean getShow() {
        return isShow;
    }

    public void setShow(Boolean show) {
        isShow = show;
    }

    public Long getConfigId() {
        return configId;
    }

    public void setConfigId(Long configId) {
        this.configId = configId;
    }

    public String getModuleId() {
        return moduleId;
    }

    public void setModuleId(String moduleId) {
        this.moduleId = moduleId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<Element> getElementList() {
        return elementList;
    }

    public void setElementList(List<Element> elementList) {
        this.elementList = elementList;
    }
}
