package com.jd.mallcoo.custom.mp.contract.base;

import cn.hutool.core.util.StrUtil;

public class BasePageRequestV2 extends  BasePageRequest {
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


    @Override
    public String validate() {
        if (needPage) {
            var msg = getPageModel().validate();
            if (!StrUtil.isEmpty(msg)) {
                return msg;
            }
        }
        return super.validate();
    }
}
