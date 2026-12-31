package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取配置信息请求
 */
public class GetConfigRequest extends BaseMallIDRequest {
    
    @ApiModelProperty(value = "配置Key")
    private String key;

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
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
        
        return null;
    }
}