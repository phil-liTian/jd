package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class GetAppTypeByDevIdRequest {

    @NotNull
    private Long devId;

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }
}
