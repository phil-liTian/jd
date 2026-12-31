package com.jd.paas.custom.mp.contract.response.page;


import com.jd.paas.custom.mp.contract.base.BaseDTO;

public class PageListResponse extends BaseDTO {

    private String pageName;

    public String getPageName() {
        return pageName;
    }

    public void setPageName(String pageName) {
        this.pageName = pageName;
    }
}
