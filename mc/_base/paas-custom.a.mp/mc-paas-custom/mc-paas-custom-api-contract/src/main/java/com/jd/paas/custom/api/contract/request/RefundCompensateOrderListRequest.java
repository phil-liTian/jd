package com.jd.paas.custom.api.contract.request;

import com.jd.paas.custom.api.contract.base.BasePageRequest;
import lombok.Data;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 15:13
 * @Desc TODO
 */
@Data
public class RefundCompensateOrderListRequest extends BasePageRequest {
    /**
     * 项目ID
     */
    private long mallId;

    /**
     * 补偿状态
     */
    private List<Integer> compensateStatusList;
}
