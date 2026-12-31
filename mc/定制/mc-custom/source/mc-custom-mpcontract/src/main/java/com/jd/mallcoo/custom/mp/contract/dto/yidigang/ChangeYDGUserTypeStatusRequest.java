package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class ChangeYDGUserTypeStatusRequest extends IdRequest {
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    @Override
    protected void setValidategt0() {
        validategt0 = true;
    }

    @Override
    public String validate() {
        if (status == null || (status != 1 && status != 2)) {
            return "状态错误";
        }
        return super.validate();
    }
}
