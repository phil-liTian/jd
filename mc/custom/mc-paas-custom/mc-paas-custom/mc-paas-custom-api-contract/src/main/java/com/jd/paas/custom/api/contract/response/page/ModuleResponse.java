package com.jd.paas.custom.api.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.util.List;

@Data
public class ModuleResponse {

    /**
     * 模块Id
     */
    @ApiModelProperty(value = "模块Id",name = "moduleId")
    private String moduleId;
    /**
     * 模块名称
     */
    @ApiModelProperty(value = "模块名称",name = "name")
    private String name;
    /**
     * 模块包含的元素
     */
    @ApiModelProperty(value = "模块包含的元素",name = "elementList")
    private List<ElementDTO> elementList;

    /**
     * 是否显示
     */
    @JsonProperty("show")
    @ApiModelProperty(value = "是否显示",name = "show")
    private Boolean isShow;
}
