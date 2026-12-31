package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;

import cn.hutool.core.util.StrUtil;

public class ApplyRecordRequest extends BaseUserIdRequest {

    private PageModel page;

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
