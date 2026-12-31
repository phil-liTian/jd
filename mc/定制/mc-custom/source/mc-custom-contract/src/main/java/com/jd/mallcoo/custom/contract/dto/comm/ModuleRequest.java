package com.jd.mallcoo.custom.contract.dto.comm;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class ModuleRequest extends ModulsByNameRequest {
    private String moduleId;


    public String getModuleId() {
        return moduleId;
    }

    public void setModuleId(String moduleId) {
        this.moduleId = moduleId;
    }
}
