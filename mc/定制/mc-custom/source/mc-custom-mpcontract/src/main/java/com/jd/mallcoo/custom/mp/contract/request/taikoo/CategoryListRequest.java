package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/6/10 16:36
 * @Desc TODO
 */
public class CategoryListRequest extends BaseMallIDRequest {
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
