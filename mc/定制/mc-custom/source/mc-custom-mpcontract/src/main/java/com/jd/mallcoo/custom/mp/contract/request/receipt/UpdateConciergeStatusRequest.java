package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 更新礼宾台状态请求
 */
@ApiModel(value = "更新礼宾台状态请求")
public class UpdateConciergeStatusRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "礼宾台ID", required = true)
    @NotNull(message = "礼宾台ID不能为空")
    private Long id;

    @ApiModelProperty(value = "状态：1-启用，0-禁用", required = true)
    @NotNull(message = "状态不能为空")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}