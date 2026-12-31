package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 广播，失物等类别
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
@ApiModel(value = "广播服务，失物/拾捡 类别")
public class ServiceRegisterCategoryDto {
    @ApiModelProperty(value = "分类ID")
    @JsonProperty("ID")
    private String id;

    @ApiModelProperty(value = "分类名称")
    @JsonProperty("Name")
    private  String name;

    @ApiModelProperty(value = "模板")
    @JsonProperty("Template")
    private  String template;

    @ApiModelProperty(value = "参数")
    @JsonProperty("Parameters")
    private List<ServiceRegisterParameterDto> parameters;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getTemplate() {
        return template;
    }

    public void setTemplate(String template) {
        this.template = template;
    }

    public List<ServiceRegisterParameterDto> getParameters() {
        return parameters;
    }

    public void setParameters(List<ServiceRegisterParameterDto> parameters) {
        this.parameters = parameters;
    }
}
