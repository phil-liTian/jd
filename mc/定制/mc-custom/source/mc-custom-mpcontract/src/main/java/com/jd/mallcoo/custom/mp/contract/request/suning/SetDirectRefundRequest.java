package com.jd.mallcoo.custom.mp.contract.request.suning;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 17:13
 * @desc : 文件描述
 */
public class SetDirectRefundRequest extends IdRequest {
    private Boolean isDirect = false;

    private String reason;


    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public Boolean getDirect() {
        return isDirect;
    }

    public void setDirect(Boolean direct) {
        isDirect = direct;
    }
}
