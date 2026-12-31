package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.OrderDto;
import com.jd.mallcoo.tuan.api.contract.dto.OrderItemDto;
import com.jd.mallcoo.tuan.api.contract.dto.RefundOrderDto;
import com.jd.mallcoo.tuan.api.contract.dto.TuanGoodsInfoDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class DetailModel {
    /**
     * 订单
     */
    @Schema(description = "订单")
    @JsonProperty("Order")
    private OrderDto order;

    /**
     * 退单
     */
    @Schema(description = "退单")
    @JsonProperty("RefundOrder")
    private RefundOrderDto refundOrder;

    /**
     * 订单详情集合
     */
    @Schema(description = "订单详情集合")
    @JsonProperty("Orders")
    private List<OrderItemDto> orders;

    /**
     * 商场电话
     */
    @Schema(description = "商场电话")
    @JsonProperty("Phone")
    private String phone;

    /**
     * MD5签名
     */
    @Schema(description = "MD5签名")
    @JsonProperty("Sign")
    private String sign;

    /**
     * 是否使用支付中心
     */
    @Schema(description = "是否使用支付中心")
    @JsonProperty("NewPay")
    private boolean newPay;

    @Schema(description = "商品信息列表")
    @JsonProperty("GoodsInfos")
    private List<TuanGoodsInfoDto> goodsInfos;

    /**
     * 商场是否开启买家留言
     */
    @Schema(description = "商场是否开启买家留言")
    @JsonProperty("IsOpenBuyerMsg")
    private boolean openBuyerMsg;
}