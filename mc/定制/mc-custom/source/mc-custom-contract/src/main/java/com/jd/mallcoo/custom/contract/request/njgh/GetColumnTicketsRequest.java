package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 南京光环来宾楼 - 按栏目查询票种列表请求（C端）
 *
 * @author liuxiaoqing45
 */
public class GetColumnTicketsRequest extends BaseMallIDRequest {

    @JsonProperty("ColumnId")
    @ApiModelProperty(value = "栏目ID", required = true)
    private Long columnId;

    public Long getColumnId() { return columnId; }
    public void setColumnId(Long columnId) { this.columnId = columnId; }
}