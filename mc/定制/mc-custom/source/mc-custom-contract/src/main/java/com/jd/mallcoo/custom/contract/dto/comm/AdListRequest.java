package com.jd.mallcoo.custom.contract.dto.comm;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/3/20 15:41
 * @Desc TODO
 */
public class AdListRequest extends BaseMallIDRequest {
    /**
     * 模块Id
     */
    private String moduleId;

    public String getModuleId() {
        return moduleId;
    }

    public void setModuleId(String moduleId) {
        this.moduleId = moduleId;
    }
}
