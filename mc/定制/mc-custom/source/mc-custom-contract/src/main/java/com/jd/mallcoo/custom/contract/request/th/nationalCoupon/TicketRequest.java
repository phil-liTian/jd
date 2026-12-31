package com.jd.mallcoo.custom.contract.request.th.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-08-14
 */
public class TicketRequest extends BaseMallIDRequest {
    /**
     * appid
     */
    @JsonProperty("AppId")
    private  String appId;

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }
}
