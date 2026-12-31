package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@ApiModel(value = "ConsumeDTO")
public class ConsumeDTO {
    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    public Long projectID;

    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    public Long shopID;

    /**
     * 获得积分
     */
    @ApiModelProperty(value = "获得积分")
    public BigDecimal bonus;

    /**
     * 当前可用积分
     */
    @ApiModelProperty(value = "当前可用积分")
    public BigDecimal curBonus;

    /**
     * 历史总积分
     */
    @ApiModelProperty(value = "历史总积分")
    public BigDecimal totalBonus;

    /**
     * 备注信息
     */
    @ApiModelProperty(value = "备注信息")
    public String remark;

    /**
     * 记录创建时间
     */
    @ApiModelProperty(value = "记录创建时间")
    public LocalDateTime createTime;

    /**
     * 交易ID
     */
    @ApiModelProperty(value = "交易ID")
    public String tradeID;

    /**
     * 卡级Id
     */
    @ApiModelProperty(value = "卡级Id")
    public Long cardTypeId;

    /**
     * 基础消费积分
     */
    @ApiModelProperty(value = "基础消费积分")
    public BigDecimal basicConsumeBonus;

    public ConsumeDTO() {
        bonus = BigDecimal.ZERO;
        curBonus = BigDecimal.ZERO;
        totalBonus = BigDecimal.ZERO;
    }

    public Long getProjectID() {
        return projectID;
    }

    public void setProjectID(Long projectID) {
        this.projectID = projectID;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getCurBonus() {
        return curBonus;
    }

    public void setCurBonus(BigDecimal curBonus) {
        this.curBonus = curBonus;
    }

    public BigDecimal getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(BigDecimal totalBonus) {
        this.totalBonus = totalBonus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getTradeID() {
        return tradeID;
    }

    public void setTradeID(String tradeID) {
        this.tradeID = tradeID;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public BigDecimal getBasicConsumeBonus() {
        return basicConsumeBonus;
    }

    public void setBasicConsumeBonus(BigDecimal basicConsumeBonus) {
        this.basicConsumeBonus = basicConsumeBonus;
    }
}
