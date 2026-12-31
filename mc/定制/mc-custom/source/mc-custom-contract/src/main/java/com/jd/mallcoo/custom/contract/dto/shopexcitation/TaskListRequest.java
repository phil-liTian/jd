package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import com.jd.mallcoo.custom.contract.base.PageModel;
import io.swagger.annotations.ApiModelProperty;

public class TaskListRequest extends  ShopExcitationBase {

    @ApiModelProperty(value = "分页")
    private PageModel pageModel;

    /**
     * 0：已结束
     * 1：进行中
     */
    @ApiModelProperty(value = "0：已结束，1：进行中")
    private Integer type;

    public PageModel getPageModel() {
        return pageModel;
    }

    public void setPageModel(PageModel pageModel) {
        this.pageModel = pageModel;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    @Override
    public String validate() {
        if(type==null){
            return "未选择类型";
        }
        if(pageModel==null){
            return "没有分页信息";
        }
        return super.validate();
    }
}
