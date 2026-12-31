package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 14:50
 * @desc : 文件描述
 */
public class InvoicePYTCancelRequest {

    @JsonProperty("main")
    public List<InvoiceMainCancelModel> main;

    public static class  InvoiceMainCancelModel{
        /**
         * 业务单号
         */
        @JsonProperty("salesbillNo")
        public String salesbillNo;

        /**
         * 操作备注
         */
        @JsonProperty("processRemark")
        public String processRemark;
    }

}
