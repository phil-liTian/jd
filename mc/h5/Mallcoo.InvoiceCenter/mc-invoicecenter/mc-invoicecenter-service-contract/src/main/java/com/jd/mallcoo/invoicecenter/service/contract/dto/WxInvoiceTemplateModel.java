package com.jd.mallcoo.invoicecenter.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/27 17:57
 * @desc : 文件描述
 */
public class WxInvoiceTemplateModel {
    @JsonProperty("invoice_info")
    public InvoiceInfoModel invoice_info;

    public static  class  InvoiceInfoModel{
        public  InvoiceInfoModel(){}
        public  InvoiceInfoModel(String payee,String type,TemplateBaseInfoModel base_info){
            this.base_info = base_info;
            this.type = type;
            this.payee = payee;
        }
        @JsonProperty("payee")
        public String payee;
        @JsonProperty("type")
        public String type;
        @JsonProperty("base_info")
        public TemplateBaseInfoModel base_info;
    }

    public static  class TemplateBaseInfoModel{
        public  TemplateBaseInfoModel(){}
        public  TemplateBaseInfoModel(String logo_url,String title){
            this.logo_url = logo_url;
            this.title = title;
        }
        @JsonProperty("logo_url")
        public String logo_url;
        @JsonProperty("title")
        public String title;
    }
}
