package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdRequest;

/**
 * @author : penghaiqing3
 * @date : 2024/4/10 14:18
 * @desc : 文件描述
 */
public class SyncProductFieldSetRequest extends BaseMallIdRequest {
    private String toSession;

    private Long toMallID;

    public String getToSession() {
        return toSession;
    }

    public void setToSession(String toSession) {
        this.toSession = toSession;
    }

    public Long getToMallID() {
        return toMallID;
    }

    public void setToMallID(Long toMallID) {
        this.toMallID = toMallID;
    }
}
