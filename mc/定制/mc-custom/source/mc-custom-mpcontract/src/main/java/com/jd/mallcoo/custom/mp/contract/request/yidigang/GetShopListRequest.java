package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class GetShopListRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "商户名称")
    private String name;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}