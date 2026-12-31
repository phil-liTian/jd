package com.jd.mallcoo.custom.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * C端子服务列表查询请求
 */
public class XTDSubServiceApiRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "主服务ID", required = true)
    @JsonProperty("ParentId")
    private long parentId;

    public long getParentId() {
        return parentId;
    }

    public void setParentId(long parentId) {
        this.parentId = parentId;
    }
}