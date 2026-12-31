package com.jd.mallcoo.custom.mp.contract.response.xingheCZK;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class RewardRecordDTO extends BaseDto {

    @ApiModelProperty(value = "记录编号")
    private String recordNo;

    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    @ApiModelProperty(value = "订单ID")
    private Long orderID;

    @ApiModelProperty(value = "UserID")
    private long userID;

    /**
     * 记录类型
     * 1：积分
     * 2：券
     * 3：提货卡
     */
    @ApiModelProperty(value = "记录类型")
    private Integer type;

    @ApiModelProperty(value = "积分值")
    private Long bonus;

    @ApiModelProperty(value = "券名称")
    private String name;

    @ApiModelProperty(value = "规则ID")
    private long ruleID;

    @ApiModelProperty(value = "券投放ID")
    private long putID;

    @ApiModelProperty(value = "券码")
    private String vCode;

    @ApiModelProperty(value = "数量")
    private Integer count;

    @ApiModelProperty(value = "提货卡 ID")
    private long cardActID;

    @ApiModelProperty(value = "提货卡活动编号")
    private String cardActNo;

    /**
     * 提货卡商品ID，星河关联唯一值
     */
    @ApiModelProperty(value = "提货卡商品ID")
    private String cardProductID;

    /**
     * 提货卡商品Bin ID，星河关联唯一值
     */
    @ApiModelProperty(value = "提货卡商品Bin")
    private String productBinID;

    /**
     * 提货卡 制卡成功 卡号
     */
    @ApiModelProperty(value = "卡号")
    private String storeCardNo;

    /**
     * 记录状态
     * -2： 回退失败
     * -1： 失败
     *  1： 成功
     *  2： 回退成功
     */
    @ApiModelProperty(value = "记录状态")
    private int status;

    @ApiModelProperty(value = "日志")
    private List<OperateLogDto> logs;

    @ApiModelProperty(value = "RefID")
    private String refID;


    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getOrderID() {
        return orderID;
    }

    public void setOrderID(Long orderID) {
        this.orderID = orderID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getBonus() {
        return bonus;
    }

    public void setBonus(Long bonus) {
        this.bonus = bonus;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public long getPutID() {
        return putID;
    }

    public void setPutID(long putID) {
        this.putID = putID;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public long getCardActID() {
        return cardActID;
    }

    public void setCardActID(long cardActID) {
        this.cardActID = cardActID;
    }

    public String getCardActNo() {
        return cardActNo;
    }

    public void setCardActNo(String cardActNo) {
        this.cardActNo = cardActNo;
    }

    public String getCardProductID() {
        return cardProductID;
    }

    public void setCardProductID(String cardProductID) {
        this.cardProductID = cardProductID;
    }

    public String getProductBinID() {
        return productBinID;
    }

    public void setProductBinID(String productBinID) {
        this.productBinID = productBinID;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public List<OperateLogDto> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogDto> logs) {
        this.logs = logs;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }
}
