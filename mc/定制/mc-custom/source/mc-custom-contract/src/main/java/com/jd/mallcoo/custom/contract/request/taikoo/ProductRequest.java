package com.jd.mallcoo.custom.contract.request.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商品请求
 */
public class ProductRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "分类id")
    private Long cateId;


    public Long getCateId() {
        return cateId;
    }

    public void setCateId(Long cateId) {
        this.cateId = cateId;
    }
}