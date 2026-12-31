package com.jd.paas.custom.mp.contract.request;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/18 15:37
 * @Desc TODO
 */
@Data
public class CompensateOrderLogListRequest extends BaseMallIdRequest {
    /**
     * 订单号
     */
    private String orderNo;
}
