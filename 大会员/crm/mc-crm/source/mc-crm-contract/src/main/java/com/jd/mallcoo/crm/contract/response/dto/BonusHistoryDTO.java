package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

@ApiModel(value = "会员积分变更记录")
public class BonusHistoryDTO {

    @ApiModelProperty(value = "积分类型")
    private String bonusType;

    @ApiModelProperty(value = "积分值")
    private BigDecimal bonus;

    @ApiModelProperty(value = "积分时间")
    private LocalDateTime bonusTime;

    @ApiModelProperty(value = "备注描述")
    private String desc;

    @ApiModelProperty(value = "积分历史记录ID")
    private String bonusHistoryID;

//    @ApiModelProperty(value = "子集团ID")
//    private long subGroupID;
//
//    @ApiModelProperty(value = "子集团名称")
//    private String subGroupName;

    @ApiModelProperty(value = "项目ID")
    private long projectID;

    @ApiModelProperty(value = "项目名称")
    private String projectName;

    @ApiModelProperty(value = "单号")
    private String transactionNo;

    @ApiModelProperty(value = "商户名称")
    private String shopName;

    @ApiModelProperty(value = "消费金额")
    private BigDecimal amount;

    @ApiModelProperty(value = "消费商品信息")
    private List<ConsumeSkuDTO> consumeSku;

    @ApiModelProperty(value = "订单总金额=应付金额+优惠金额")
    private BigDecimal totalAmount;

    @ApiModelProperty(value = "优惠金额")
    private BigDecimal promotionAmount;

    @ApiModelProperty(value = "交易时间")
    private Date tradeTime;

    public Date getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(Date tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getBonusType() {
        return bonusType;
    }

    public void setBonusType(String bonusType) {
        this.bonusType = bonusType;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getBonusHistoryID() {
        return bonusHistoryID;
    }

    public void setBonusHistoryID(String bonusHistoryID) {
        this.bonusHistoryID = bonusHistoryID;
    }

//    public long getSubGroupID() {
//        return subGroupID;
//    }
//
//    public void setSubGroupID(long subGroupID) {
//        this.subGroupID = subGroupID;
//    }
//
//    public String getSubGroupName() {
//        return subGroupName;
//    }
//
//    public void setSubGroupName(String subGroupName) {
//        this.subGroupName = subGroupName;
//    }

//    public long getMallId() {
//        return mallID;
//    }
//
//    public void setMallId(long mallID) {
//        this.mallID = mallID;
//    }

    public String getTransactionNo() {
        return transactionNo;
    }

    public void setTransactionNo(String transactionNo) {
        this.transactionNo = transactionNo;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public List<ConsumeSkuDTO> getConsumeSku() {
        return consumeSku;
    }

    public void setConsumeSku(List<ConsumeSkuDTO> consumeSku) {
        this.consumeSku = consumeSku;
    }

    public BigDecimal getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(BigDecimal totalAmount) {
        this.totalAmount = totalAmount;
    }

    public BigDecimal getPromotionAmount() {
        return promotionAmount;
    }

    public void setPromotionAmount(BigDecimal promotionAmount) {
        this.promotionAmount = promotionAmount;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public long getProjectID() {
        return projectID;
    }

    public void setProjectID(long projectID) {
        this.projectID = projectID;
    }
}
