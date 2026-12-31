package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

public class UpdateDrawLotsStatusRequest extends BaseMallIDRequest {
    /**
     * 状态
     */
    private int status;

    private List<Long> idList;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public List<Long> getIdList() {
        return idList;
    }

    public void setIdList(List<Long> idList) {
        this.idList = idList;
    }
}
