package com.jd.mallcoo.custom.contract.request.common;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-10-26
 */
public class ComponentRequest extends BaseMallIDRequest {
    /**
     * Code
     */
    @JsonProperty(value = "Code")
    @ApiModelProperty(name = "Code",value = "组件code，后端可用")
    private  String code;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
