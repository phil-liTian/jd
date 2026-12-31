package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.task.core.client.dto.SharePaymentOrderResponse;
import lombok.Data;

import java.util.List;

/**
 * 异步分账结果
 */
@Data
public class AsyncShareOrderResult {

    /**
     * 是否成功
     */
    @JsonProperty("IsSuccess")
    private boolean isSuccess;

    /**
     * 分帐单列表
     */
    @JsonProperty("ShareOrderList")
    private List<SharePaymentOrderResponse> shareOrderList;
}
