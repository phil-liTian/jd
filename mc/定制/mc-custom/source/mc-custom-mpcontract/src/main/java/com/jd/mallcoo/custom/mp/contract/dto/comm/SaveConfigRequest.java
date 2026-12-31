package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 保存配置信息请求
 */
public class SaveConfigRequest extends BaseMallIDRequest {
    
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

    @Override
    public String validate() {
        String baseValidate = super.validate();
        if (baseValidate != null) {
            return baseValidate;
        }
        
        if (key == null || key.trim().isEmpty()) {
            return "配置Key不能为空";
        }
        
        if (keyName == null || keyName.trim().isEmpty()) {
            return "配置名称不能为空";
        }
        
        return null;
    }
}