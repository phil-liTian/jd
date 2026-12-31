package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

/**
 * @Author penghaiqing3
 * @Date 2025/8/28 11:36
 * @Desc TODO
 */
public class UseCouponTempSyncRequest implements ICustomValidate {
    /**
     * 项目ID
     */
    private long mallId;

    /**
     * 券码
     */
    private String couponCode;

    public String getCouponCode() {
        return couponCode;
    }

    public void setCouponCode(String couponCode) {
        this.couponCode = couponCode;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    @Override
    public String validate() {
        return "";
    }
}
