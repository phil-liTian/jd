package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseMallIdRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 16:33
 * @desc : 文件描述
 */
public class QueryInvoiceOrderListRequest extends QueryInvoiceOrderRequest {

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    public int PageIndex = 1;

    /**
     * 页容量
     */
    @JsonProperty("PageSize")
    public int PageSize = 10;

    /**
     * 关联ID
     */
    @JsonProperty("RefId")
    public String RefId;

    /**
     * 开票业务
     */
    @JsonProperty("BusinessType")
    public Integer BusinessType;
}
