package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import io.swagger.annotations.ApiModelProperty;

/**
 * 绑定在主服务上的 Content 服务模块引用
 */
public class XTDModuleRefDto {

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