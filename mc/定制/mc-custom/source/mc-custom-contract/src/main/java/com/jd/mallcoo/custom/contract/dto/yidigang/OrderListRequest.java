package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;

import cn.hutool.core.util.StrUtil;

public class OrderListRequest extends BaseUserIdRequest {
    private boolean isInvoiceList;
    private PageModel page;

    public boolean getIsInvoiceList() {
        return isInvoiceList;
    }

    public void setIsInvoiceList(boolean isInvoiceList) {
        this.isInvoiceList = isInvoiceList;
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
