package com.jd.mallcoo.custom.mp.contract.request.jinguanghua;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

/**
 * @author liuxiaoqing45
 * @date 2022-01-13
 */
public class StoredCardExcelDto {


    @ExcelAttribute(order =0,headerName = "orderno")
    private String orderNo;


    @ExcelAttribute(order =1,headerName = "cardorderno")
    private String cardOrderNo;


    @ExcelAttribute(order =2,headerName = "storecardno")
    private String storeCardNo;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getCardOrderNo() {
        return cardOrderNo;
    }

    public void setCardOrderNo(String cardOrderNo) {
        this.cardOrderNo = cardOrderNo;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }
}
