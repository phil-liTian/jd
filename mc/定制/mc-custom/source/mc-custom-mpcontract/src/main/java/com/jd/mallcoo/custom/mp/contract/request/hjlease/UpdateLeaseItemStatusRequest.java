package com.jd.mallcoo.custom.mp.contract.request.hjlease;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateLeaseItemStatusRequest extends BaseMallIDRequest {

    /*ID*/
    private Long id;
    public Long getId() {
        return id;
    }
    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    private Integer status;
    public Integer getStatus() {
        return status;
    }
    public void setStatus(Integer status) {
        this.status = status;
    }



}
