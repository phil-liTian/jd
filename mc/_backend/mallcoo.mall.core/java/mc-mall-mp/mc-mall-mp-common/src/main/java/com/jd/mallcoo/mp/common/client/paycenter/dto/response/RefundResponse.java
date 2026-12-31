package com.jd.mallcoo.mp.common.client.paycenter.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

@Data
@Accessors(chain = true)
public class RefundResponse {

    private Integer code;

    private String message;

    private Object data;
}
