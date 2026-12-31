package com.jd.paas.custom.api.core.client.trdHttp.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/7/15 11:27
 * @Desc TODO
 */
@Data
public class YsTradeInfoModel {

    private Boolean success;
    @JsonProperty("shop_uid")
    private String shopUid;
    private String orderno;
    @JsonProperty("transaction_id")
    private String transactionId;
    private String id;
    //@JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String ordertime;
    private Double totalprice;
    private String err;
    /**
     * 错误码
     */
    private int errno = 0;
}
