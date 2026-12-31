package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;
import io.swagger.annotations.ApiModelProperty;

public class PayOrderListRequest extends BaseUserIdRequest {
    /**
     * 支付状态
     */
    @ApiModelProperty(value = "支付状态")
    private Integer status;

    /**
     * 分页
     */
    @ApiModelProperty(value = "分页")
    private PageModel pageModel;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public PageModel getPageModel() {
        return pageModel;
    }

    public void setPageModel(PageModel pageModel) {
        this.pageModel = pageModel;
    }
}
