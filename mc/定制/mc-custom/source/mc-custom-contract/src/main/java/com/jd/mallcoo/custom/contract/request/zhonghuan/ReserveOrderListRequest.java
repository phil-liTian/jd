package com.jd.mallcoo.custom.contract.request.zhonghuan;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */

public class ReserveOrderListRequest extends BaseMallIDRequest {

    @JsonProperty(value = "LastId")
    @ApiModelProperty(value = "上一页最后一条数据ID,第一页传0",name = "LastId")
    private long lastId;


    @JsonProperty(value = "PageSize")
    @ApiModelProperty(value = "上一页最后一条数据ID,第一页传0",name = "PageSize")
    private long pageSize;
    /**
     * 状态
     * 0：待入场
     * 1：已入场
     * 2：未入场
     * 3: 已取消
     */
    @JsonProperty(value = "Status")
    @ApiModelProperty(value = "状态( 0：待入场,1：已入场,2：未入场,3: 已取消,不传:全部)",name = "PageSize")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getPageSize() {
        return pageSize;
    }

    public void setPageSize(long pageSize) {
        this.pageSize = pageSize;
    }

    public long getLastId() {
        return lastId;
    }

    public void setLastId(long lastId) {
        this.lastId = lastId;
    }
}
