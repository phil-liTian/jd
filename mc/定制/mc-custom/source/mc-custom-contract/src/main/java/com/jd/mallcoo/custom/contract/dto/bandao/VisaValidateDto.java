package com.jd.mallcoo.custom.contract.dto.bandao;

/**
 * @author liuxiaoqing45
 * @date 2025-05-19
 */
public class VisaValidateDto {

    private  String orderNo;

    private  String validateUrl;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getValidateUrl() {
        return validateUrl;
    }

    public void setValidateUrl(String validateUrl) {
        this.validateUrl = validateUrl;
    }
}
