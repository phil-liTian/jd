package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class BonusHistoryUserProjectExport {
    /**
     * 积分变更记录id
     */
    @ExcelIgnore
    private Long id;
    /**
     * 会员卡号
     */
    @ExcelProperty(value = "会员卡号")
    private String cardNo;
    /**
     * 用户手机号
     */
    @ExcelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 积分时间
     */
    @ExcelProperty(value = "积分时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime bonusTime;
    /**
     * 动作名称
     */
    @ExcelProperty(value = "积分变更类型")
    private String actionName;
    /**
     * 变更积分
     */
    @ExcelProperty(value = "增减积分")
    private BigDecimal bonus;
    /**
     * 创建人
     */
    @ExcelProperty(value = "创建人")
    private String creater;
    /**
     * 创建时间
     */
    @ExcelProperty(value = "创建时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;
    /**
     * 描述
     */
    @ExcelProperty(value = "描述")
    private String bhuDesc;
    /**
     * 业务ID
     */
    @ExcelProperty(value = "业务ID")
    private String businessSourceId;
    /**
     * 业务参数
     */
    @ExcelProperty(value = "业务参数")
    private String businessSourceData;

    @ExcelIgnore
    private Integer bonusAction;

    /**
     * 更新时间
     */
    @ExcelProperty(value = "更新时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime updateTime;

    /**
     * 更新人
     */
    @ExcelProperty(value = "操作人")
    private String updater;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public String getActionName() {
        return actionName;
    }

    public void setActionName(String actionName) {
        this.actionName = actionName;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getBhuDesc() {
        return bhuDesc;
    }

    public void setBhuDesc(String bhuDesc) {
        this.bhuDesc = bhuDesc;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }
}
