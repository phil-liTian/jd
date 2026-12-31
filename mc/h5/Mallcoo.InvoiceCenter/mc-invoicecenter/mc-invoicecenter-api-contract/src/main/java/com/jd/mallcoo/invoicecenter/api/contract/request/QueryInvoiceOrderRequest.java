package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseMallIdRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 15:32
 * @desc : 查询开票信息
 */
public class QueryInvoiceOrderRequest extends BaseMallIdRequest {

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    public long UID;

    /**
     * 发票中心订单号
     */
    @JsonProperty("InvoiceOrderNo")
    public String InvoiceOrderNo;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    public Long ShopID;
}
