package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;


public class WYComponentConfigRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "组件类型")
    private int componentType;

    public int getComponentType() {
        return componentType;
    }

    public void setComponentType(int componentType) {
        this.componentType = componentType;
    }

}
