package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.alibaba.excel.annotation.ExcelProperty;

/**
 * 绿能用户信息表
 */
public class TaikooUserInfoExcelDto {

    @ExcelProperty(order =0,value = "会员卡号")
    private String cardNo;

    @ExcelProperty(order =1,value = "手机号")
    private String mobile;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
