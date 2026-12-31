package com.jd.mallcoo.custom.mp.contract.request.hjlease;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetLeaseItemListRequest extends BasePageRequest {

    /**
     * 物品名称
     */
    @ApiModelProperty(value = "Title")
    private String title;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
