package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.List;

/**
 * 核销撤销响应
 */
@Data
public class CancelUseResult {
    private List<CancelUseResultItem> couponInfoList;
}