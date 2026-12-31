package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BasePageRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 17:01
 * @desc : 分页获取发票配置项
 */
public class InvoiceConfigPageRequest extends BasePageRequest {
    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private Long mallId;


    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}
