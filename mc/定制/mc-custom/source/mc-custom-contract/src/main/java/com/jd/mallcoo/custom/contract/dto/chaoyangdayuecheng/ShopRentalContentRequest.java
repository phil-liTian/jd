package com.jd.mallcoo.custom.contract.dto.chaoyangdayuecheng;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;
import io.swagger.annotations.ApiModelProperty;

public class ShopRentalContentRequest extends BaseMallIDRequest {
    /**
     * 分类id
     */
    @ApiModelProperty(value = "分类id")
    private long configID;

    private PageModel page;


    public long getConfigID() {
        return configID;
    }

    public void setConfigID(long configID) {
        this.configID = configID;
    }


    public PageModel getPage() {
        return page;
    }

    public void setPage(PageModel page) {
        this.page = page;
    }

    @Override
    public String validate() {
        var errormsg = page.validate();
        if (!StrUtil.isEmpty(errormsg)) {
            return errormsg;
        }
        return super.validate();
    }

}
