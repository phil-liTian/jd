package com.jd.mallcoo.custom.mp.contract.base;

public class ChangeStatusRequest extends IdRequest {
    /**
     * 操作状态 0:冻结 1:启用 -1:删除
     */
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
