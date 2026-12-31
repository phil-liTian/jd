package com.jd.mallcoo.custom.mp.contract.request.common;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-10-28
 */
public class UpdateCustomComponentRequest extends BaseMallIDRequest {
    /**
     * 组件code
     */
    @JsonProperty(value = "ComponentCode")
    private String componentCode;
    /**
     * 组件内容
     */
    @JsonProperty(value = "ComponentContent")
    private String componentContent;

    public String getComponentCode() {
        return componentCode;
    }

    public void setComponentCode(String componentCode) {
        this.componentCode = componentCode;
    }

    public String getComponentContent() {
        return componentContent;
    }

    public void setComponentContent(String componentContent) {
        this.componentContent = componentContent;
    }
}
