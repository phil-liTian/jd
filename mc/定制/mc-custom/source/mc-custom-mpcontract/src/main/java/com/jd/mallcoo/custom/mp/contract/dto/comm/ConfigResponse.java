package com.jd.mallcoo.custom.mp.contract.dto.comm;

import io.swagger.annotations.ApiModelProperty;

/**
 * 配置信息响应
 */
public class ConfigResponse {
    
    @ApiModelProperty(value = "配置ID")
    private Long id;
    
    @ApiModelProperty(value = "商场ID")
    private Long mallId;
    
    @ApiModelProperty(value = "配置Key")
    private String key;
    
    @ApiModelProperty(value = "配置名称")
    private String keyName;
    
    @ApiModelProperty(value = "配置描述")
    private String keyDescription;
    
    @ApiModelProperty(value = "配置项JSON")
    private String configItemsJson;
    
    @ApiModelProperty(value = "配置值JSON")
    private String configValuesJson;
    
    @ApiModelProperty(value = "权限点")
    private String permissionPoint;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public String getKeyName() {
        return keyName;
    }

    public void setKeyName(String keyName) {
        this.keyName = keyName;
    }

    public String getKeyDescription() {
        return keyDescription;
    }

    public void setKeyDescription(String keyDescription) {
        this.keyDescription = keyDescription;
    }

    public String getConfigItemsJson() {
        return configItemsJson;
    }

    public void setConfigItemsJson(String configItemsJson) {
        this.configItemsJson = configItemsJson;
    }

    public String getConfigValuesJson() {
        return configValuesJson;
    }

    public void setConfigValuesJson(String configValuesJson) {
        this.configValuesJson = configValuesJson;
    }

    public String getPermissionPoint() {
        return permissionPoint;
    }

    public void setPermissionPoint(String permissionPoint) {
        this.permissionPoint = permissionPoint;
    }
}