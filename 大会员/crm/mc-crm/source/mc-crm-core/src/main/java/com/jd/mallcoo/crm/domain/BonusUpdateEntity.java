package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;

public class BonusUpdateEntity {
    public BonusUpdateEntity(){
        bonus=BigDecimal.ZERO;
        dStatus=1;
        totalBonus=BigDecimal.ZERO;
    }
    /// <summary>
    /// 调用状态（0:失败，1：成功）
    /// </summary>
    private int dStatus;
    /// <summary>
    /// 返回说明
    /// </summary>
    private String message;
    private BigDecimal bonus;
    private long memberID;
    private String cardNo;
    private  String mobile;
    private BigDecimal totalBonus;

    public int getdStatus() {
        return dStatus;
    }

    public void setdStatus(int dStatus) {
        this.dStatus = dStatus;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public long getMemberID() {
        return memberID;
    }

    public void setMemberID(long memberID) {
        this.memberID = memberID;
    }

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

    public BigDecimal getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(BigDecimal totalBonus) {
        this.totalBonus = totalBonus;
    }
}
