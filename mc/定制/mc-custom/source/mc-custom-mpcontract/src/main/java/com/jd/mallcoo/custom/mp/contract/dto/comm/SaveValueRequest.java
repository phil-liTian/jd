package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 保存配置信息请求
 */
public class SaveValueRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "配置Key")
    private String key;

    @ApiModelProperty(value = "配置值JSON")
    private String configValuesJson;

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public String getConfigValuesJson() {
        return configValuesJson;
    }

    public void setConfigValuesJson(String configValuesJson) {
        this.configValuesJson = configValuesJson;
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

        if (configValuesJson == null || configValuesJson.trim().isEmpty()) {
            return "配置名称不能为空";
        }

        return null;
    }
}