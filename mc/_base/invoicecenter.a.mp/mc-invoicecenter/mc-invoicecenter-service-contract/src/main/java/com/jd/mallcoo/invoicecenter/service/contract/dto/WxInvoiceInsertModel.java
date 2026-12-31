package com.jd.mallcoo.invoicecenter.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class WxInvoiceInsertModel {
    @JsonProperty("appid")
    public String appid;

    @JsonProperty("card_id")
    public String card_id;

    @JsonProperty("order_id")
    public String order_id;

    @JsonProperty("card_ext")
    public CardExtModel card_ext;

    public static class CardExtModel {
        @JsonProperty("nonce_str")
        public String nonce_str;

        @JsonProperty("user_card")
        public WxUserCardModel user_card;
    }

    public static class WxUserCardModel {
        @JsonProperty("invoice_user_data")
        public InvoiceUserDataModel invoice_user_data;
    }

    public static class InvoiceUserDataModel {
        @JsonProperty("billing_no")
        public String billing_no;

        @JsonProperty("billing_code")
        public String billing_code;

        @JsonProperty("check_code")
        public String check_code;

        @JsonProperty("fee")
        public double fee;

        @JsonProperty("s_pdf_media_id")
        public String s_pdf_media_id;

        @JsonProperty("title")
        public String title;

        @JsonProperty("billing_time")
        public long billing_time;

        @JsonProperty("fee_without_tax")
        public double fee_without_tax;

        @JsonProperty("tax")
        public double tax;

        @JsonProperty("info")
        public List<ProduceModel> info;

        @JsonProperty("buyer_number")
        public String buyer_number;

        @JsonProperty("buyer_address_and_phone")
        public String buyer_address_and_phone;

        @JsonProperty("buyer_bank_account")
        public String buyer_bank_account;

        @JsonProperty("seller_number")
        public String seller_number;

        @JsonProperty("seller_bank_account")
        public String seller_bank_account;
    }

    public static class ProduceModel {

        public ProduceModel() {
        }

        public ProduceModel(String name, int num, int dj, String dw) {
            this.name = name;
            this.num = num;
            this.price = dj;
            this.unit = dw;
        }

        @JsonProperty("name")
        public String name;

        @JsonProperty("num")
        public int num;

        @JsonProperty("price")
        public int price;

        @JsonProperty("unit")
        public String unit;
    }
}
