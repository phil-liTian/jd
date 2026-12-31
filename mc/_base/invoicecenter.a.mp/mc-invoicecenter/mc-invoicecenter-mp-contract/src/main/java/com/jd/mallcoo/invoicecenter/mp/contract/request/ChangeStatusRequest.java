package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/7/28 11:07
 * @desc : 文件描述
 */
public class ChangeStatusRequest<T> extends BaseIdRequest<T> {
    /**
     * 状态
     */
    @JsonProperty("Status")
    private int status;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
