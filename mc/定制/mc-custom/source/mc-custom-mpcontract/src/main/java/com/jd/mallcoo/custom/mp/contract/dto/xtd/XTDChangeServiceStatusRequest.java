package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 切换服务状态请求
 */
public class XTDChangeServiceStatusRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "服务ID", required = true)
    private long id;

    @ApiModelProperty(value = "目标状态：1=启用，2=禁用", required = true)
    private int status;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}