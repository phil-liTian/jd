package com.jd.mallcoo.cardvoucher.dto.v2.openapi.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 券码Model
 */
@Data
public class BatchUseCouponIn implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 券码【必填】
     */
    private String vCode;
}
