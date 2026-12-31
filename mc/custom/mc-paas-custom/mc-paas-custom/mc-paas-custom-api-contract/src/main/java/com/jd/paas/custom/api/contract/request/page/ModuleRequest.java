package com.jd.paas.custom.api.contract.request.page;


import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

@Data
public class ModuleRequest extends ModulsByNameRequest {

    @ApiModelProperty(value = "模块Id")
    private String moduleId;
}
