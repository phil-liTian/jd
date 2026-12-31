package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import com.jd.mallcoo.custom.contract.base.PageModel;
import io.swagger.annotations.ApiModelProperty;

public class RevenueListRequest extends  ShopExcitationBase{
    /**
     * 分页
     */
    @ApiModelProperty(value = "分页")
    private PageModel pageModel;

    private Long taskId;

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public PageModel getPageModel() {
        return pageModel;
    }

    public void setPageModel(PageModel pageModel) {
        this.pageModel = pageModel;
    }
}
