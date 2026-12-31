package com.jd.mallcoo.mp.common.client.paycenter.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;

@Data
@Accessors(chain = true)
public class RefundRequest {

    private String refundNo;

    private String orderNo;

    private BigDecimal amount;

    private Long operatorUserId;

    private String operatorName;

    private String refundDes;
}
