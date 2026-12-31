package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 删除服务请求（主服务和子服务共用）
 */
public class XTDDeleteServiceRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "服务ID", required = true)
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}