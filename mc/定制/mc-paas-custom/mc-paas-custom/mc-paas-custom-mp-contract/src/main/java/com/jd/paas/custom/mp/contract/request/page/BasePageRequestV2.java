package com.jd.paas.custom.mp.contract.request.page;


import com.jd.paas.custom.mp.contract.base.BasePageRequest;

public class BasePageRequestV2 extends BasePageRequest {
    private PageModel pageModel;

    public PageModel getPageModel() {
        if (pageModel == null || pageModel.getPageIndex() == 0) {
            pageModel = new PageModel();
            pageModel.setPageIndex(super.getPageIndex());
            pageModel.setPageSize(super.getPageSize());
        }
        return pageModel;
    }

    private Boolean needPage = true;

    public void cancelPage(){
        needPage=false;
        setPageIndex(0);
    }
}
