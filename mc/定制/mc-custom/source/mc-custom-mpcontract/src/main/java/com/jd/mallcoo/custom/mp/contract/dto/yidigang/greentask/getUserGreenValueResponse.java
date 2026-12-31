package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class getUserGreenValueResponse extends BaseDto {
    /**
     * 用户id
     */
    @ExcelProperty("用户Id")
    private Long userId;
    @ExcelProperty("用户名")
    private String userName;

    @ExcelIgnore
    private String avatar;
    @ExcelProperty("手机号")
    private String mobile;
    @ExcelProperty("会员卡号")
    private String cardNo;

    /**
     * 当前可用的绿意值
     */
    @ExcelProperty("绿意值")
    private Long value;

    /**
     * 累计的绿意值
     */
    @ExcelProperty("累计绿意值")
    private Long cumulativelyValue;

    /**
     * 自然月累计的绿意值
     */

    @ExcelProperty("当月绿意值")
    private Long monthCumulativelyValue;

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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public Long getValue() {
        return value;
    }

    public void setValue(Long value) {
        this.value = value;
    }

    public Long getCumulativelyValue() {
        return cumulativelyValue;
    }

    public void setCumulativelyValue(Long cumulativelyValue) {
        this.cumulativelyValue = cumulativelyValue;
    }

    public Long getMonthCumulativelyValue() {
        return monthCumulativelyValue;
    }

    public void setMonthCumulativelyValue(Long monthCumulativelyValue) {
        this.monthCumulativelyValue = monthCumulativelyValue;
    }
}
