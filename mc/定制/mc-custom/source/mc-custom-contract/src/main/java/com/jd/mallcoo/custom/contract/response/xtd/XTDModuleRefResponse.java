package com.jd.mallcoo.custom.contract.response.xtd;

import io.swagger.annotations.ApiModelProperty;

/**
 * C端主服务关联的 Content 服务模块
 */
public class XTDModuleRefResponse {

    @ApiModelProperty("Content 服务模块 ID")
    private Integer moduleId;

    @ApiModelProperty("Content 服务模块名称")
    private String moduleName;

    public Integer getModuleId() {
        return moduleId;
    }

    public void setModuleId(Integer moduleId) {
        this.moduleId = moduleId;
    }

    public String getModuleName() {
        return moduleName;
    }

    public void setModuleName(String moduleName) {
        this.moduleName = moduleName;
    }
}