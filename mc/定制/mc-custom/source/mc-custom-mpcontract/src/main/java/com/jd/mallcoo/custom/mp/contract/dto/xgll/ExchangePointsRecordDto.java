package com.jd.mallcoo.custom.mp.contract.dto.xgll;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

/**
 * @author : penghaiqing3
 * @date : 2024/5/23 15:20
 * @desc : 文件描述
 */
public class ExchangePointsRecordDto {
    /**
     * 兑换单号
     */
    @ExcelAttribute(order =0,headerName = "兑换单号")
    @ExcelProperty(value = "兑换单号")
    private String exchangeNo;

    /**
     * 手机号
     */
    @ExcelAttribute(order =1,headerName = "手机号")
    @ExcelProperty(value = "手机号")
    private String mobile;

    /**
     * 会员卡号
     */
    @ExcelAttribute(order =2,headerName = "会员卡号")
    @ExcelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * SLC卡号
     */
    @ExcelAttribute(order =3,headerName = "SLC卡号")
    @ExcelProperty(value = "SLC卡号")
    private String destUserId;

    /**
     * 原积分
     */
    @ExcelAttribute(order =4,headerName = "原积分")
    @ExcelProperty(value = "原积分")
    private Long originPoints;

    /**
     * 兑换积分
     */
    @ExcelAttribute(order =5,headerName = "兑换积分")
    @ExcelProperty(value = "兑换积分")
    private Long destPoints;

    /**
     * 兑换状态
     */
    @ExcelAttribute(order =6,headerName = "兑换状态")
    @ExcelProperty(value = "兑换状态")
    private String status;

    /**
     * 兑换时间
     */
    @ExcelAttribute(order =7,headerName = "兑换时间")
    @ExcelProperty(value = "兑换时间")
    private String createTime;

    public String getExchangeNo() {
        return exchangeNo;
    }

    public void setExchangeNo(String exchangeNo) {
        this.exchangeNo = exchangeNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getDestUserId() {
        return destUserId;
    }

    public void setDestUserId(String destUserId) {
        this.destUserId = destUserId;
    }

    public Long getOriginPoints() {
        return originPoints;
    }

    public void setOriginPoints(Long originPoints) {
        this.originPoints = originPoints;
    }

    public Long getDestPoints() {
        return destPoints;
    }

    public void setDestPoints(Long destPoints) {
        this.destPoints = destPoints;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }
}
