package com.jd.mallcoo.custom.contract.dto.comm;

import com.jd.mallcoo.custom.contract.base.IdRequest;

import java.util.List;

public class SaveModuleRequest extends IdRequest {
    private String moduleId;
    private String name;
    private List<Element> elementList;
    private Boolean isShow;
    private Boolean showLink;

    private Boolean showDelEle;

    private Boolean showAddEle;
    private String moduleImg;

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

    public Boolean getShow() {
        return isShow;
    }

    public void setShow(Boolean show) {
        isShow = show;
    }

    public Boolean getShowLink() {
        return showLink;
    }

    public void setShowLink(Boolean showLink) {
        this.showLink = showLink;
    }

    public Boolean getShowDelEle() {
        return showDelEle;
    }

    public void setShowDelEle(Boolean showDelEle) {
        this.showDelEle = showDelEle;
    }

    public Boolean getShowAddEle() {
        return showAddEle;
    }

    public void setShowAddEle(Boolean showAddEle) {
        this.showAddEle = showAddEle;
    }

    public String getModuleImg() {
        return moduleImg;
    }

    public void setModuleImg(String moduleImg) {
        this.moduleImg = moduleImg;
    }
}
