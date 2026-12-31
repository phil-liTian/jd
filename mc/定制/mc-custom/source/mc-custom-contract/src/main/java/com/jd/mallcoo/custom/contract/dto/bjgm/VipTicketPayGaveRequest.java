package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class VipTicketPayGaveRequest extends BaseUserIdRequest {
    private String serialId;
    private String num;

    public String getSerialId() {
        return serialId;
    }

    public void setSerialId(String serialId) {
        this.serialId = serialId;
    }

    public String getNum() {
        return num;
    }

    public void setNum(String num) {
        this.num = num;
    }
}
