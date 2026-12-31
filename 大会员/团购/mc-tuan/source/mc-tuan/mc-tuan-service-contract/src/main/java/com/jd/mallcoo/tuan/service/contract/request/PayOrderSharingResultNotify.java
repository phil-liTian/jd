package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class PayOrderSharingResultNotify {

    /**
     * 应用id
     */
    @JsonProperty("PayTargetId")
    private Integer payTargetId;

    /**
     * 分账渠道单号
     */
    @JsonProperty("ChannelShareOrderId")
    private String channelShareOrderId;

    /**
     * 支付渠道
     */
    @JsonProperty("Channel")
    private Integer channel;

    /**
     * 分账业务订单号，如果传入需要分账，如果业务需要关心分账结构，请务必传，否则随机生成
     */
    @JsonProperty("ShareOrderNo")
    private String shareOrderNo;

    /**
     * 支付中心分账成功流水单号
     */
    @JsonProperty("PayShareFlowId")
    private String payShareFlowId;

    /**
     * 支付中心分账单号
     */
    @JsonProperty("PayShareOrderId")
    private String payShareOrderId;

    /**
     * 分账完成时间，格式为：yyyy-MM-dd HH:dd:ss
     */
    @JsonProperty("ShareCompletedTime")
    private String shareCompletedTime;

    /**
     * 分账状态 1：待分账，2：分账中，  3:分账成功，4：分账失败，5：待解冻 ,6:分账失败，自动重试
     */
    @JsonProperty("ShareStatus")
    private Integer shareStatus;

    /**
     * 分账错误描述，冗余，暂时不提供分账失败状态
     */
    @JsonProperty("ErrMsg")
    private String errMsg;

    /**
     * 分账收款商户Id
     */
    @JsonProperty("MchId")
    private Long mchId;

    /**
     * 分账收款商户号
     */
    @JsonProperty("MchNo")
    private String mchNo;

    /**
     * 分账金额，分为单位
     */
    @JsonProperty("Amount")
    private Long amount;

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
}
