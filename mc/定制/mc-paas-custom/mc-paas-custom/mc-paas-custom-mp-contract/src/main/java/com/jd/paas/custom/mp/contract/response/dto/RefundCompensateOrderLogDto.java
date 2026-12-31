package com.jd.paas.custom.mp.contract.response.dto;

import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/18 15:38
 * @Desc TODO
 */
@Data
public class RefundCompensateOrderLogDto {
    /**
     * 关联业务单号
     */
    private String refNo;

    /**
     * 操作信息
     */
    private String message;

    /**
     * 操作人ID
     */
    private long operatorID;
    /**
     * 操作人名称
     */
    private String operatorName;

    /**
     * 操作时间
     */
    private LocalDateTime operatorTime;
}
