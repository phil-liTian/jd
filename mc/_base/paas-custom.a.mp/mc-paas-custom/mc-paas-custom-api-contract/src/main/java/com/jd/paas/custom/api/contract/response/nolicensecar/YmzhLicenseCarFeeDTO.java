package com.jd.paas.custom.api.contract.response.nolicensecar;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/6/17 14:54
 * @Desc TODO
 */
@Data
public class YmzhLicenseCarFeeDTO {
    /**
     * 请求是否成功 0成功
     */
    private int resCode;

    private String resMsg;

    /**
     * 总金额
     */
    private double totalAmount;

    /**
     * 本次应付金额
     */
    private double unPayAmount;

    private String feeId;
}
