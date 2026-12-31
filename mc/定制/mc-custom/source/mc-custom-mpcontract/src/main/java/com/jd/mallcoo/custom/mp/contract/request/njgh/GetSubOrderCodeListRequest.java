package com.jd.mallcoo.custom.mp.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 南京光环来宾楼 - 根据子单ID获取码记录列表请求（B端）
 *
 * @author liuxiaoqing45
 */
public class GetSubOrderCodeListRequest extends BaseMallIDRequest {

    @JsonProperty("SubOrderId")
    @NotNull(message = "子单ID不能为空")
    @ApiModelProperty(value = "子单ID", required = true)
    private Long subOrderId;

    public Long getSubOrderId() { return subOrderId; }
    public void setSubOrderId(Long subOrderId) { this.subOrderId = subOrderId; }
}