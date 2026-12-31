package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class UserBonusExport {
    /**
     * 记录id
     */
    @ExcelIgnore
    private Long id;
    /**
     * 用户id
     */
    @ExcelProperty("用户id")
    @ExcelIgnore
    private Long userId;
    /**
     * 手机
     */
    @ExcelProperty("手机")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 积分池id
     */
    @ExcelProperty("积分池id")
    private Long bonusPoolId;
    /**
     * 积分池名称
     */
    @ExcelProperty("积分池名称")
    private String bonusPoolName;
    /**
     * 剩余可用积分
     */
    @ExcelProperty("剩余可用积分")
    private BigDecimal bonus;
    /**
     * 即将清零积分
     */
    @ExcelProperty("即将清零积分")
    private BigDecimal clearBonus;
    /**
     * 创建时间
     */
    @ExcelProperty(value = "创建时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;
    /**
     * 清零时间
     */
    @ExcelProperty(value = "清零时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime clearTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getClearBonus() {
        return clearBonus;
    }

    public void setClearBonus(BigDecimal clearBonus) {
        this.clearBonus = clearBonus;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }
}
