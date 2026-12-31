package com.jd.paas.custom.api.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

@Data
public class ModuleResponse {

    /**
     * 模块Id
     */
    private String moduleId;
    /**
     * 模块名称
     */
    private String name;
    /**
     * 模块包含的元素
     */
    private List<ElementDTO> elementList;

    /**
     * 是否显示
     */
    @JsonProperty("show")
    private Boolean isShow;
}
