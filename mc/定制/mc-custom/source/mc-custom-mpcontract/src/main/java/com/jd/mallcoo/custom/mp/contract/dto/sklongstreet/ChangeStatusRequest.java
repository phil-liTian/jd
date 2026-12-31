package com.jd.mallcoo.custom.mp.contract.dto.sklongstreet;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class ChangeStatusRequest extends IdRequest {
    /**
     * 修改上下架状态
     * 0：下架
     * 1：上架
     */
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
