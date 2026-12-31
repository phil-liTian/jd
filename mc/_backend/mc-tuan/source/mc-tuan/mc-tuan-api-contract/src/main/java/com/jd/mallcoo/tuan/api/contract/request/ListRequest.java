package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.base.UserRequestBase;
import lombok.Data;

/**
 * 券列表查询
 */
@Data
public class ListRequest extends UserRequestBase {
    /**
     * 订单号
     */
    @JsonProperty("OrderId")
    private String orderId;
}
