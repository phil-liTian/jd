package com.jd.paas.custom.api.contract.response.nolicensecar;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/6/17 17:25
 * @Desc TODO
 */

@Data
public class YmzhParkFeeNotifyDTO {
    private String parkId;
    private String feeId;
    private String orderNo;
    private String thirdTradeNo;
    private String barcode;
    private String payTime;
    private int unPayAmount;
    private int amount;
    private int deductionAmount;
    private int payChannel;
    private int payType;
}
