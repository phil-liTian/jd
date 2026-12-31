package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.Bonus;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
public class BonusWrapper extends Bonus {
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 积分池名称
     */
    private String bonusPoolName;
    /**
     * 即将清零的积分
     */
    private BigDecimal clearBonus;
    /**
     * 清零时间
     */
    private LocalDateTime clearTime;


    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }

    public BigDecimal getClearBonus() {
        return clearBonus;
    }

    public void setClearBonus(BigDecimal clearBonus) {
        this.clearBonus = clearBonus;
    }

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }
}
