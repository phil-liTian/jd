package com.jd.mallcoo.custom.contract.dto.comm;

import java.util.HashMap;
import java.util.List;

public class ModulResponse {

    /**
     * 模块Id
     */
    private String moduleId;
    /**
     * 模块名称
     */
    private String name;
    /**
     * 模块包含的元素
     */
    private List<Element> elementList;
    private Boolean isShow;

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
}
