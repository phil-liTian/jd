package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 14:09
 * @Desc TODO
 */
public class GiftExchangeRequest extends BaseMallIDRequest {
    /**
     * 礼品id
     */
    private long id;

    /**
     * 来源业务单号(唯一性)
     */
    private String businessId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 购买数量
     */
    private int count = 1;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }
}
