package com.jd.mallcoo.custom.mp.contract.request.xinghePoint;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

public class MonthIntegralDeductionRecordRequest extends BasePageRequest {

    //
    // 摘要:
    //     集团ID
    private long groupID;

    /**
     * 商户ID
     */
    private Long shopID;

    private String shopName;

    /**
     * 报表年份
     */
    private String year;
    private String month;

    public long getGroupID() {
        return groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getYear() {
        return year;
    }

    public void setYear(String year) {
        this.year = year;
    }

    public String getMonth() {
        return month;
    }

    public void setMonth(String month) {
        this.month = month;
    }
}
