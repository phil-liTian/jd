package com.jd.mallcoo.sms.center.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.sms.center.mp.contract.base.IdLongBaseRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-01-24
 */
public class UpdateNoticeStatusRequest extends IdLongBaseRequest {
    /**
     * -1:冻结
     * 0:正常
     * -2:删除
     */
    @JsonProperty("Status")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
