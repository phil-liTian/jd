package com.jd.mallcoo.open.api.web.model.clientuser;

import lombok.Data;

/**
 * 消费支付信息
 */
@Data
public class ConsumePay {
    private String payType;
    private Double payAmount;
}
