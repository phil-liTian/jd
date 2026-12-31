package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 活动分类列表查询请求
 */
@ApiModel(value = "活动分类列表查询请求")
public class ClassifyListRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "状态：1-启用，0-禁用")
    private Integer status;

    @ApiModelProperty(value = "礼宾台ID")
    private Long conciergeId;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getConciergeId() {
        return conciergeId;
    }

    public void setConciergeId(Long conciergeId) {
        this.conciergeId = conciergeId;
    }
}