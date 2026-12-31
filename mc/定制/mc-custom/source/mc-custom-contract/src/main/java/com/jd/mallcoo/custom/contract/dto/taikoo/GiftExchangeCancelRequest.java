package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 14:09
 * @Desc TODO
 */
public class GiftExchangeCancelRequest extends BaseMallIDRequest {
    /**
     * 来源业务单号(唯一性)
     */
    private String businessId;

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }
}
