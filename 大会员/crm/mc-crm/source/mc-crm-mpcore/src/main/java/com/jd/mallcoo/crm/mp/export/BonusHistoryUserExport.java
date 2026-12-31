package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-19
 */
public class BonusHistoryUserExport {
    /**
     * 积分变更记录id
     */
    @ExcelProperty(value = "记录id")
    private Long id;
    /**
     * 项目ID from project id
     */
    @ExcelProperty(value = "项目id")
    private Long projectId;
    /**
     * 积分池名称
     */
    @ExcelProperty(value = "积分池名称")
    private String bonusPoolName;
    /**
     * 积分池id
     */
    @ExcelProperty(value = "积分池id")
    private Long bonusPoolId;
    /**
     * 会员卡号
     */
    @ExcelProperty(value = "会员卡号")
    private String cardNo;
    /**
     * 用户手机号
     */
    @ExcelProperty(value = "手机号")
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
     * 增减积分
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

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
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
}
