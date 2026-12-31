package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 10:09
 * @desc : 文件描述
 */
public class WxAuthRequest {
    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    public long MallID ;

    /**
     * 发票中心订单号
     */
    @JsonProperty("InvoiceOrderNo")
    public String InvoiceOrderNo ;

    /**
     * 1:授权成功  0：拒绝授权
     */
    @JsonProperty("AuthStatus")
    public int AuthStatus ;
}
