package com.jd.mallcoo.custom.contract.request.hangtiankej;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 认证状态查询请求（API端-通用）
 * @author JoyCode
 * @date 2025-03-06
 */
@ApiModel(description = "认证状态查询请求")
public class HangtiankejCertStatusRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "认证类型：1-写字楼，2-酒店", required = true)
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}