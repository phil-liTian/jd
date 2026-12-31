package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-14
 */
public class HuiJuPageDto implements ICustomValidate {
    @ApiModelProperty(value = "页索引，从1开始", required = true, name = "PageIndex")
    @JsonProperty("PageIndex")
    private int pageIndex;

    /**
     * 每页数量，最小为1.
     */
    @ApiModelProperty(value = "每页数量，最小为1", required = true, name = "PageSize")
    @JsonProperty("PageSize")
    private int pageSize;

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

    @Override
    public String validate() {
        if (pageIndex <= 0) {
            return "页索引，从1开始";
        }
        if (pageSize < 1) {
            return "每页数量，最小为1";
        }
        return null;
    }
}
