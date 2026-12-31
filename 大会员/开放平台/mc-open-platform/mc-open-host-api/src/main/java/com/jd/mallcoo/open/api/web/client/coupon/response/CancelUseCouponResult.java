package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.List;

/**
 * 核销撤销结果V2
 */
@Data
public class CancelUseCouponResult {
    private List<CancelUseCouponResultItem> couponInfoList;
}