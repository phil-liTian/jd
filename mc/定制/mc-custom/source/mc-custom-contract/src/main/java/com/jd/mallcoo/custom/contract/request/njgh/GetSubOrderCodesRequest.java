package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 南京光环来宾楼 - 按子单ID查询唯一码列表请求（C端）
 *
 * @author liuxiaoqing45
 */
public class GetSubOrderCodesRequest extends BaseUserIdRequest {

    @JsonProperty("SubOrderId")
    @NotNull(message = "子单ID不能为空")
    @ApiModelProperty(value = "子单ID", required = true)
    private Long subOrderId;

    public Long getSubOrderId() { return subOrderId; }
    public void setSubOrderId(Long subOrderId) { this.subOrderId = subOrderId; }
}