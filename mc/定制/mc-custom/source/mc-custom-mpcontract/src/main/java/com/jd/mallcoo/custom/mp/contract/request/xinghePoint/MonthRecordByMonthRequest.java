package com.jd.mallcoo.custom.mp.contract.request.xinghePoint;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class MonthRecordByMonthRequest extends BaseMallIDRequest {

    /**
     * 报表年份
     */
    private String year;
    private String month;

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
