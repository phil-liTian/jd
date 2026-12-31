package com.jd.mallcoo.custom.contract.dto.dlsdgc;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;

/**
 * @author liuxiaoqing45
 * @date 2022-03-13
 */
public class ExchangeOrderRequest extends BaseMallIDRequest {
    /**
     * 分页数据
     */
    private PageModel page;

    public PageModel getPage() {
        return page;
    }

    public void setPage(PageModel page) {
        this.page = page;
    }
}
