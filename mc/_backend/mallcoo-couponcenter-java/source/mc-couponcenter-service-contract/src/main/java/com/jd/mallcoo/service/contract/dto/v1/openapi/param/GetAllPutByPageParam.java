package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 分页获取指定商场所有的投放信息 接口入参
 */
@ApiModel("分页获取指定商场所有的投放信息 接口入参")
public class GetAllPutByPageParam {

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    /**
     * 创建时间-开始时间
     */
    @ApiModelProperty(value = "创建时间-开始时间", required = false)
    private LocalDateTime CreateTimeStart;

    /**
     * 创建时间-结束时间
     */
    @ApiModelProperty(value = "创建时间-结束时间", required = false)
    private LocalDateTime CreateTimeEnd;

    /**
     * 每页条数
     */
    @ApiModelProperty(value = "每页条数", required = true)
    private int PageSize;

    /**
     * 当前页码
     */
    @ApiModelProperty(value = "当前页码", required = true)
    private int PageIndex;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public LocalDateTime getCreateTimeStart() {
        return CreateTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        CreateTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return CreateTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        CreateTimeEnd = createTimeEnd;
    }

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int pageSize) {
        PageSize = pageSize;
    }

    public int getPageIndex() {
        return PageIndex;
    }

    public void setPageIndex(int pageIndex) {
        PageIndex = pageIndex;
    }
}
