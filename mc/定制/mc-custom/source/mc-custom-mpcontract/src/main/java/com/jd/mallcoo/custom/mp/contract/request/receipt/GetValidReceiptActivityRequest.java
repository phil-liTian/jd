package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 查询当前有效的小票活动请求
 */
@ApiModel(value = "查询当前有效的小票活动请求")
public class GetValidReceiptActivityRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "需排除的活动ID")
    private Long excludeActivityId;

    public Long getExcludeActivityId() {
        return excludeActivityId;
    }

    public void setExcludeActivityId(Long excludeActivityId) {
        this.excludeActivityId = excludeActivityId;
    }
}