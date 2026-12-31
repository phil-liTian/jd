package com.jd.mallcoo.custom.mp.contract.request.ifc;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;


public class GetVenueListRequest extends BasePageRequest {

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    @ApiModelProperty(value = "卡状态：1：上架；2：下架")
    private Integer status;

    @ApiModelProperty(value = "场馆名称")
    private String title;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }
}
