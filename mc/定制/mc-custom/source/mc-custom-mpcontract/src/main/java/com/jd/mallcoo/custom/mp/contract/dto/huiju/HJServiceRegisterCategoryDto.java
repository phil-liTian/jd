package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-21
 */
public class HJServiceRegisterCategoryDto {

    @JsonProperty(value = "Id")
    private String id;
    /**
     * 配置id
     */
    @JsonProperty(value = "ConfigId")
    private  long configId;

    /**
     * 商场ID
     */
    @JsonProperty(value = "MallID")
    private long mallId;

    /**
     * 分类名称
     */
    @JsonProperty(value = "Name")
    private  String name;

    /**
     * 参数
     */
    @JsonProperty("Parameters")
    private List<ServiceRegisterParameterDto> parameters;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getConfigId() {
        return configId;
    }

    public void setConfigId(long configId) {
        this.configId = configId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<ServiceRegisterParameterDto> getParameters() {
        return parameters;
    }

    public void setParameters(List<ServiceRegisterParameterDto> parameters) {
        this.parameters = parameters;
    }
}
