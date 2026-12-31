package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 15:32
 * @desc : 查询开票配置
 */
public class QueryInvoiceConfigRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    public long MallID;

    /**
     * 开票业务
     */
    @JsonProperty("BusinessType")
    public int BusinessType;

    /**
     * 业务编号
     */
    @JsonProperty("Busnumber")
    public String Busnumber;
}
