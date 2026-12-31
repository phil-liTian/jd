package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 回滚订单请求参数
 */
@Data
public class RollBackOrderRequest {

    /**
     * 业务类型,团购传1
     */
    @JsonProperty("businessType")
    private int businessType;

    /**
     * 商品id
     */
    @JsonProperty("goodsId")
    private long goodsId;

    /**
     * 商场ID
     */
    @JsonProperty("mallId")
    private long mallId;

    /**
     * 第三方传入的订单ID
     */
    @JsonProperty("orderNo")
    private String orderNo;

    /**
     * 是否为异常回滚订单
     */
    @JsonProperty("IsAbnormalOrder")
    private boolean isAbnormalOrder;
}
