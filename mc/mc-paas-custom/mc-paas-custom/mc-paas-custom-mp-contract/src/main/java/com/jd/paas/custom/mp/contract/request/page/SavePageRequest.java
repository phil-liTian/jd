package com.jd.paas.custom.mp.contract.request.page;


import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;

public class SavePageRequest extends GetByIdAndMallIdRequest {
    private String pageName;

    public String getPageName() {
        return pageName;
    }

    public void setPageName(String pageName) {
        this.pageName = pageName;
    }
}
