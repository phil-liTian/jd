package com.jd.mallcoo.crm.contract.request.consume;

import java.util.List;

public class ExternalSystemDetail {
    /// <summary>
    /// 外部系统类型
    /// </summary>
    private Integer externalsystemtype;
    /// <summary>
    /// 外部系统标签
    /// </summary>
    private List<String> externalTag;

    public Integer getExternalsystemtype() {
        return externalsystemtype;
    }

    public void setExternalsystemtype(Integer externalsystemtype) {
        this.externalsystemtype = externalsystemtype;
    }

    public List<String> getExternalTag() {
        return externalTag;
    }

    public void setExternalTag(List<String> externalTag) {
        this.externalTag = externalTag;
    }


}
