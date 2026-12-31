package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;

public class MyGreenValueRequest extends BaseUserIdRequest {
    private PageModel pageModel;

    public PageModel getPageModel() {
        return pageModel;
    }

    public void setPageModel(PageModel pageModel) {
        this.pageModel = pageModel;
    }
}
