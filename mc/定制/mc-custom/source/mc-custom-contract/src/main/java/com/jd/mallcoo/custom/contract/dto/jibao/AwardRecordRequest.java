package com.jd.mallcoo.custom.contract.dto.jibao;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;
import io.swagger.annotations.ApiModelProperty;

public class AwardRecordRequest extends BaseUserIdRequest {
    /**
     * 分页
     */
    @ApiModelProperty(value = "分页")
    private PageModel pageModel;

    public PageModel getPageModel() {
        return pageModel;
    }

    public void setPageModel(PageModel pageModel) {
        this.pageModel = pageModel;
    }
}
