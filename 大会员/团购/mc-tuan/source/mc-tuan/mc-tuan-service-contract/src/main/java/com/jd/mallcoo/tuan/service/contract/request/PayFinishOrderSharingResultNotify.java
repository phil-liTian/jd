package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 支付中心完结分账单结果通知
 */
@Data
public class PayFinishOrderSharingResultNotify {

    /**
     * MallId
     */
    @JsonProperty("MallId")
    private Long mallId;

    /**
     * 业务订单号
     */
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 支付中心订单号
     */
    @JsonProperty("PayOrderId")
    private String payOrderId;

    /**
     * 应用id
     */
    @JsonProperty("PayTargetId")
    private Integer payTargetId;

    /**
     * 渠道完结分账单号
     */
    @JsonProperty("ChannelShareOrderId")
    private String channelShareOrderId;

    /**
     * 支付渠道
     */
    @JsonProperty("Channel")
    private Integer channel;

    /**
     * 业务完结分账单号，注意唯一
     */
    @JsonProperty("ShareOrderNo")
    private String shareOrderNo;

    /**
     * 支付中心完结分账单号
     */
    @JsonProperty("PayShareOrderId")
    private String payShareOrderId;

    /**
     * 完结分账时间，格式为：yyyy-MM-dd HH:dd:ss
     */
    @JsonProperty("FinishSharingTime")
    private String finishSharingTime;

    /**
     * 完结分账状态  1:受理成功,2:处理中,3:分账成功,4:处理失败，已关单,5:异常,已关单
     */
    @JsonProperty("FinishSharingStatus")
    private Integer finishSharingStatus;

    /**
     * 错误描述，冗余，暂时不提供失败状态
     */
    @JsonProperty("ErrMsg")
    private String errMsg;
}
