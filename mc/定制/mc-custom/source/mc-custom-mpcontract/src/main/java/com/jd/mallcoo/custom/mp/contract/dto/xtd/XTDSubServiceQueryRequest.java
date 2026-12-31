package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 子服务列表分页查询请求
 * 不传 parentId 时查询该商场下全部子服务
 */
public class XTDSubServiceQueryRequest extends BasePageRequest {

    @ApiModelProperty("主服务ID（可选，传入时只查询该主服务下的子服务）")
    private Long parentId;

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }
}