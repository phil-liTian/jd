package com.jd.mallcoo.custom.contract.request.hjcar;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetOrderDetailRequest extends BaseUserIdRequest {
    @ApiModelProperty(value = "id")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
