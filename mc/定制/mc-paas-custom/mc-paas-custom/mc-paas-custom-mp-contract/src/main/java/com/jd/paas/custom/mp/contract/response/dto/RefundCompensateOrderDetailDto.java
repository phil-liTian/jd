package com.jd.paas.custom.mp.contract.response.dto;

import lombok.Data;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/18 16:11
 * @Desc TODO
 */
@Data
public class RefundCompensateOrderDetailDto extends RefundCompensateOrderDto{
    /**
     * 消费信息
     */
    private List<ConsumeOrderDto> consumeDataList;
}
