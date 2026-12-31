package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 根据商场ID和ID列表获取请求
 */
@Data
@Accessors(chain = true)
public class CVRByMallIDAndIDsRequest {
    private Long mallId;
    private List<Long> ids;
}