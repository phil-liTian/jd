package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 南京光环来宾楼 - 刷新子单状态请求（C端）
 *
 * @author liuxiaoqing45
 */
public class RefreshSubOrderStatusRequest extends BaseUserIdRequest {

    @JsonProperty("SubOrderId")
    @NotNull(message = "子单ID不能为空")
    @ApiModelProperty(value = "子单ID", required = true)
    private Long subOrderId;

    public Long getSubOrderId() { return subOrderId; }
    public void setSubOrderId(Long subOrderId) { this.subOrderId = subOrderId; }
}