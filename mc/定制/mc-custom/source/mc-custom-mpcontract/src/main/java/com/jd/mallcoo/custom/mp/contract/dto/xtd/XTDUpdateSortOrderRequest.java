package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 单条修改服务 SortOrder 请求
 * 适用于主服务和子服务，只更新排序权重
 */
public class XTDUpdateSortOrderRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "服务ID", required = true)
    private long id;

    @ApiModelProperty(value = "排序权重", required = true)
    private long sortOrder;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(long sortOrder) {
        this.sortOrder = sortOrder;
    }
}