package com.jd.paas.custom.api.contract.response.nolicensecar;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.math.BigDecimal;

/**
 * @Author penghaiqing3
 * @Date 2025/3/18 20:18
 * @Desc TODO
 */
@Data
public class NoLicenseCarOutDTO {
        /** 请求是否成功 */
        private boolean success;

        /** 响应状态码 */
        private int code;

        /** 响应消息 */
        private String message;

        /** 停车详细数据 */
        private NoLicenseCarOutData data;

        /**
         * 详细数据内部类
         */
        @Data
        public static class NoLicenseCarOutData {
            /** 车牌号 */
            @JsonProperty("cardNo")
            private String cardNo;

            /**
             * 服务费用
             * 使用 BigDecimal 以确保金额计算的精确性
             */
            @JsonProperty("serviceFee")
            private BigDecimal serviceFee;

            /** 订单号 */
            @JsonProperty("orderNo")
            private String orderNo;
        }
    }
