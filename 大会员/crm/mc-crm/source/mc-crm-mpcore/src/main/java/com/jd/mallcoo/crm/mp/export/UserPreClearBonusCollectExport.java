package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;

import java.math.BigDecimal;

public class UserPreClearBonusCollectExport {
    /**
     * 姓名
     */
    @ExcelProperty("姓名")
    private String userName;

    /**
     * 手机号
     */
    @ExcelProperty("手机")
    private String mobile;

    /**
     * 会员卡等级
     */
    @ExcelProperty("会员卡等级")
    private String cardTypeTitle;

    /**
     * 积分池剩余可用总积分
     */
    @ExcelProperty("积分池剩余可用总积分")
    private BigDecimal bonusPoolTotalBonus;

    /**
     * 本商场剩余可用总积分
     */
    @ExcelProperty("本商场剩余可用总积分")
    private BigDecimal projectTotalBonus;

    /**
     * 积分池截止日期前要清零积分
     */
    @ExcelProperty("积分池截止日期前要清零积分")
    private BigDecimal bonusPoolClearBonus;

    /**
     * 本商场截止日期前要清零积分
     */
    @ExcelProperty("本商场截止日期前要清零积分")
    private BigDecimal projectClearBonus;

    /**
     * 开卡来源商场
     */
    @ExcelProperty("开卡来源商场")
    private String sourceMallName;

    /**
     * 积分清零来源商场
     */
    @ExcelProperty("积分清零来源商场")
    private String clearSourceMallName;


    public String getCardTypeTitle() {
        return cardTypeTitle;
    }

    public void setCardTypeTitle(String cardTypeTitle) {
        this.cardTypeTitle = cardTypeTitle;
    }

    public String getSourceMallName() {
        return sourceMallName;
    }

    public void setSourceMallName(String sourceMallName) {
        this.sourceMallName = sourceMallName;
    }

    public String getClearSourceMallName() {
        return clearSourceMallName;
    }

    public void setClearSourceMallName(String clearSourceMallName) {
        this.clearSourceMallName = clearSourceMallName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public BigDecimal getBonusPoolTotalBonus() {
        return bonusPoolTotalBonus;
    }

    public void setBonusPoolTotalBonus(BigDecimal bonusPoolTotalBonus) {
        this.bonusPoolTotalBonus = bonusPoolTotalBonus;
    }

    public BigDecimal getProjectTotalBonus() {
        return projectTotalBonus;
    }

    public void setProjectTotalBonus(BigDecimal projectTotalBonus) {
        this.projectTotalBonus = projectTotalBonus;
    }

    public BigDecimal getBonusPoolClearBonus() {
        return bonusPoolClearBonus;
    }

    public void setBonusPoolClearBonus(BigDecimal bonusPoolClearBonus) {
        this.bonusPoolClearBonus = bonusPoolClearBonus;
    }

    public BigDecimal getProjectClearBonus() {
        return projectClearBonus;
    }

    public void setProjectClearBonus(BigDecimal projectClearBonus) {
        this.projectClearBonus = projectClearBonus;
    }


}
