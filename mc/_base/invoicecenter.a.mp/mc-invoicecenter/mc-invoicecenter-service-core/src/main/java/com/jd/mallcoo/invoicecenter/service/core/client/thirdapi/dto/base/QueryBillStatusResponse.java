package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 14:37
 * @desc : 文件描述
 */
public class QueryBillStatusResponse {
    /**
     * 0代表异常反馈，3代表成功，4代表开票中，6代表开票失败
     */
    @JsonProperty("code")
    public int code;

    /**
     * 开票反馈结果
     */
    @JsonProperty("map")
    public KPJG map;

    @JsonProperty("message")
    public String message;

    /**
     * 开票详情
     */
    @JsonProperty("object")
    public KPXQ object;

    public static class KPJG {
        @JsonProperty(value = "kpjg")
        /**
         * 开票结果
         */
        public String kpjg;
    }

    public static class KPXQ {
        @JsonProperty(value = "kpr")
        /**
         * 开票人
         */
        public String kpr;

        @JsonProperty(value = "fphm")
        /**
         * 发票号码
         */
        public String fphm;

        @JsonProperty(value = "fpdm")
        /**
         * 发票代码
         */
        public String fpdm;

        @JsonProperty(value = "kprId")
        /**
         * 开票人ID
         */
        public String kprId;
    }
}
