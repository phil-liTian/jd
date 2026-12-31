package com.jd.mallcoo.custom.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-07
 */
public class MedalDiscountOrderRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     *3:活动
     * 4：积分换礼
     */
    @JsonProperty("BusiType")
    private int busiType;
    /**
     * 业务Id
     */
    @JsonProperty("BusinessId")
    private  long businessId;
    /**
     * 业务订单号
     */
    @JsonProperty("BusinessOrderNo")
    private  String businessOrderNo;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public int getBusiType() {
        return busiType;
    }

    public void setBusiType(int busiType) {
        this.busiType = busiType;
    }

    public long getBusinessId() {
        return businessId;
    }

    public void setBusinessId(long businessId) {
        this.businessId = businessId;
    }

    public String getBusinessOrderNo() {
        return businessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        this.businessOrderNo = businessOrderNo;
    }
}
