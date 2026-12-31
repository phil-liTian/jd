package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 完结分账结果
 */
@Data
public class SharingFinishOrderResult {

    /**
     * 支付中心完结分账单号
     */
    @JsonProperty("PayFinishSharingOrderId")
    private String payFinishSharingOrderId;
}
