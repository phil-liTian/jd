package com.jd.mallcoo.custom.contract.request.renheng;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 */
public class CommunityListRequest extends BaseMallIDRequest {
    /**
     * 父级Id
     *获取所有城市的时候
     * 传0
     *
     */
    @JsonProperty(value = "ParentId")
    @ApiModelProperty(value = "父级Id",name = "ParentId")
    private Long parentId;

    /**
     * 传0表示不分页
     */
    @Min(0)
    @ApiModelProperty(value = "页索引，从1开始;传0表示不分页", required = true)
    @JsonProperty(value = "PageIndex")
    private int pageIndex;

    /**
     * 每页数量，最小为1.
     */
    @Min(0)
    @ApiModelProperty(value = "每页数量，最小为1;传0则会默认取10条", required = true)
    @JsonProperty(value = "PageSize")
    private int pageSize;

    /**
     *社区名称
     */
    @JsonProperty(value = "CommunityName")
    @ApiModelProperty(value = "社区名称(模糊搜索,ParentId传null可以查询所有社区)", required = true)
    private String communityName;

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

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

    public String getCommunityName() {
        return communityName;
    }

    public void setCommunityName(String communityName) {
        this.communityName = communityName;
    }
}
