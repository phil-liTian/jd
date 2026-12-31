package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetShopThemeTagListRequest extends BaseMallIDRequest {

    /**
     * 类型:
     * 1：商户【主题名称】
     * 2：商户分类【标签】
     * 3：商户【图例】
     * 4：【二级商户分类】
     * 5：【三级商户主题】
     */
    @ApiModelProperty(value = "类型: type=6{1/2/3/5} ; type=7{4/5}")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

}
