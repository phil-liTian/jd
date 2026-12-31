package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 退款订单查询模型
 */
@Data
public class RefundOrderQueryModel {

    private long mallId;

    @JsonFormat(pattern = "yyyy-M-d HH:mm")
    private LocalDateTime beginCreateTime;

    @JsonFormat(pattern = "yyyy-M-d HH:mm")
    private LocalDateTime endCreateTime;

    @JsonFormat(pattern = "yyyy-M-d HH:mm")
    private LocalDateTime beginRefundTime;

    @JsonFormat(pattern = "yyyy-M-d HH:mm")
    private LocalDateTime endRefundTime;

    private Long id;

    private String tuanId;

    private String orderRefundStatus;

    private String payType;

    private String keyword;

    private String orderName;

    private String tuanType;

    private String orderId;

    private String scoreRefundStatus;
}