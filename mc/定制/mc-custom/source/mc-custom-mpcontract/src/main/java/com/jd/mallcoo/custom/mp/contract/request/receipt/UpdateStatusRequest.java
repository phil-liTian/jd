package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 更新状态请求
 */
@ApiModel(value = "更新状态请求")
public class UpdateStatusRequest extends BaseIdRequest {

    @ApiModelProperty(value = "状态：1-启用，0-禁用，-1-删除", required = true)
    @NotNull(message = "状态不能为空")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}