package com.jd.mallcoo.custom.mp.contract.request.xtd.park;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 停车场配置分页查询请求
 *
 * @author liuxiaoqing45
 */
public class ParkExtendPageRequest extends BaseMallIDRequest {

    @ApiModelProperty("页码，从1开始")
    @JsonProperty("PageIndex")
    private int pageIndex = 1;

    @ApiModelProperty("每页条数，默认20")
    @JsonProperty("PageSize")
    private int pageSize = 20;

    @ApiModelProperty("停车场名称（模糊搜索）")
    @JsonProperty("ParkName")
    private String parkName;

    @ApiModelProperty("状态筛选：0=禁用，1=启用，不传则查全部")
    @JsonProperty("Status")
    private Integer status;

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}