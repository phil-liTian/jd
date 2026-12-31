package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 14:12
 * @desc : 文件描述
 */
public class QueryBillStatusRequest extends BaseInvoiceRequest {

    /**
     * 开票结果 ID
     */
    @JsonProperty("id")
    public String id;

    /**
     * 业务单号
     */
    @JsonProperty("OrderNo")
    public String OrderNo;

    /**
     * 纳税人识别号
     */
    @JsonProperty("Nsrsbh")
    public String Nsrsbh;
}
