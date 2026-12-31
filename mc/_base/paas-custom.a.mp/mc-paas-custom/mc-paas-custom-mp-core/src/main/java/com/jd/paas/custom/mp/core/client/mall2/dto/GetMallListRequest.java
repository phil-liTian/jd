package com.jd.paas.custom.mp.core.client.mall2.dto;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 获取项目列表请求参数
 */
public class GetMallListRequest {

    private int pageIndex;

    private int pageSize;

    /**
     * 集团ID集合
     */
    @ApiModelProperty(value = "集团ID集合")
    private List<Long> groupIdList;

    /**
     * 项目ID集合
     */
    @ApiModelProperty(value = "项目ID集合")
    private List<Long> mallIdList;

    /**
     * 数据状态
     */
    @ApiModelProperty(value = "数据状态")
    private List<Integer> statusList;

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

    public List<Long> getGroupIdList() {
        return groupIdList;
    }

    public void setGroupIdList(List<Long> groupIdList) {
        this.groupIdList = groupIdList;
    }

    public List<Long> getMallIdList() {
        return mallIdList;
    }

    public void setMallIdList(List<Long> mallIdList) {
        this.mallIdList = mallIdList;
    }

    public List<Integer> getStatusList() {
        return statusList;
    }

    public void setStatusList(List<Integer> statusList) {
        this.statusList = statusList;
    }

}
