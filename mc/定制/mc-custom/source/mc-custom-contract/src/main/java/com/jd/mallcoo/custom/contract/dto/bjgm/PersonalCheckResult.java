package com.jd.mallcoo.custom.contract.dto.bjgm;

/**
 * @Author penghaiqing3
 * @Date 2025/2/7 14:36
 * @Desc TODO
 */
public class PersonalCheckResult {
    /**
     * 状态码 1 正常
     */
    private int code;

    /**
     * 错误描述
     */
    private String message;

    /**
     * 是否扣费 1：扣费
     */
    private int chargeFlag;

    /**
     * 查询流水
     */
    private String orderNumber;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public int getChargeFlag() {
        return chargeFlag;
    }

    public void setChargeFlag(int chargeFlag) {
        this.chargeFlag = chargeFlag;
    }

    public String getOrderNumber() {
        return orderNumber;
    }

    public void setOrderNumber(String orderNumber) {
        this.orderNumber = orderNumber;
    }
}
