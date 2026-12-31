package com.jd.paas.custom.mp.contract.request;

import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 11:06
 * @Desc TODO
 */
@Data
public class CancelCompensateOrderRequest extends GetByIdAndMallIdRequest {
    /**
     * 撤销原因
     */
    private String cancelReason;
}

