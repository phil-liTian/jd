package com.jd.mallcoo.crm.pojo.json;

import java.util.List;

/**
 * 外部系统条件限制
 * @author gelian
 * @date 2020/9/10 19:25
 */
public class ExternalSystem {
    /**
     * 外部系统类型，1|猫酷BI系统
     */
    private Integer externalSystemType;

    /**
     * 标签
     */
    private List<String> externalTag;

    public Integer getExternalSystemType() {
        return externalSystemType;
    }

    public void setExternalSystemType(Integer externalSystemType) {
        this.externalSystemType = externalSystemType;
    }

    public List<String> getExternalTag() {
        return externalTag;
    }

    public void setExternalTag(List<String> externalTag) {
        this.externalTag = externalTag;
    }
}
