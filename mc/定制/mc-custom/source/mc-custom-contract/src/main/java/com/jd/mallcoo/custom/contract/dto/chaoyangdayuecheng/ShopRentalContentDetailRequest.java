package com.jd.mallcoo.custom.contract.dto.chaoyangdayuecheng;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;
import io.swagger.annotations.ApiModelProperty;

public class ShopRentalContentDetailRequest extends BaseMallIDRequest {
    /**
     * 内容
     */
    @ApiModelProperty(value = "内容id")
    private long contentID;

    public long getContentID() {
        return contentID;
    }

    public void setContentID(long contentID) {
        this.contentID = contentID;
    }

//    private PageModel page;
//
//    public PageModel getPage() {
//        return page;
//    }
//
//    public void setPage(PageModel page) {
//        this.page = page;
//    }

//    @Override
//    public String validate() {
//        var errormsg = page.validate();
//        if (!StrUtil.isEmpty(errormsg)) {
//            return errormsg;
//        }
//        return super.validate();
//    }

}
