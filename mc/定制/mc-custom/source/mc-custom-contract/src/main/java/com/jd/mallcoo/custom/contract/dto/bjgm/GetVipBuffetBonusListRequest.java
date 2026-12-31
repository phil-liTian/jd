package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class GetVipBuffetBonusListRequest extends BaseUserIdRequest {
    private String startDate;
    private String endDate;
    private String pageIndex;
    private String pageSize;
    private String buffetCode;

    public String getStartDate() {
        return startDate;
    }

    public void setStartDate(String startDate) {
        this.startDate = startDate;
    }

    public String getEndDate() {
        return endDate;
    }

    public void setEndDate(String endDate) {
        this.endDate = endDate;
    }

    public String getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(String pageIndex) {
        this.pageIndex = pageIndex;
    }

    public String getPageSize() {
        return pageSize;
    }

    public void setPageSize(String pageSize) {
        this.pageSize = pageSize;
    }

    public String getBuffetCode() {
        return buffetCode;
    }

    public void setBuffetCode(String buffetCode) {
        this.buffetCode = buffetCode;
    }
}
