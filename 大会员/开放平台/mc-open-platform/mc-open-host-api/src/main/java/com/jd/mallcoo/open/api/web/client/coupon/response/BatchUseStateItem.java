package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

/**
 * 批量券状态项
 */
@Data
public class BatchUseStateItem {
    private String vCode;
    private Integer useState;
}