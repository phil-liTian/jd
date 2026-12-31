package com.jd.mallcoo.custom.contract.dto.tianhuan;

import com.jd.mallcoo.contract.PageModel;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class GreenActiveRewardRequest extends BaseUserIdRequest {
    private Long activeId;
    private PageModel pageModel;

    public Long getActiveId() {
        return activeId;
    }

    public void setActiveId(Long activeId) {
        this.activeId = activeId;
    }

    public PageModel getPageModel() {
        return pageModel;
    }

    public void setPageModel(PageModel pageModel) {
        this.pageModel = pageModel;
    }
}
