package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.dto.OrderPayNotify;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

/**
 * 支付合单完成通知业务系统
 */
@EqualsAndHashCode(callSuper = true)
@Data
public class AppPayNewNotify extends AppPayNotify {

    /**
     * 订单支付信息
     */
    @JsonProperty("OrderPayNotify")
    @Schema(description = "订单支付信息")
    private List<OrderPayNotify> orderPayNotify;
}
