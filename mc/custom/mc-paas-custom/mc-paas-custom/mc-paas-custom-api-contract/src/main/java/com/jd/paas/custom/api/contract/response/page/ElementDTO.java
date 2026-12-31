package com.jd.paas.custom.api.contract.response.page;


import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.util.HashMap;
import java.util.List;


@Data
public class ElementDTO {
    /**
     * 元素名称
     */
    @ApiModelProperty(value = "元素名称",name = "name")
    private String name;
    /**
     * 元素权重
     */
    @ApiModelProperty(value = "元素权重",name = "weight")
    private Integer weight;
    /**
     * 元素包含的属性
     */
    @ApiModelProperty(value = "元素包含的属性",name = "property")
    private HashMap<String, MetaDataDTO> property;
    /**
     * 元素的扩展数据
     */
    @ApiModelProperty(value = "元素的扩展数据",name = "expand")
    private List<String> expand;
    /**
     * 链接配置
     */
    @ApiModelProperty(value = "链接配置",name = "linkConfig")
    private LinkConfigDTO linkConfig;
}