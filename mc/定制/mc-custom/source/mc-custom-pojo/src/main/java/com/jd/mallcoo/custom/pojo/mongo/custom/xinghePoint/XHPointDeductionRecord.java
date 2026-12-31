package com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 星河集团 抵扣记录
 */
@Document(collection = "XHPointDeductionRecord")
public class XHPointDeductionRecord extends BaseMallIdEntity {

    //
    // 摘要:
    //     集团ID
    @Field(value = "GroupID")
    private long groupID;

    public long getGroupID() {
        return groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    /// <summary>
    /// 记录单号
    /// </summary>
    @Field(value = "OrderNo")
    private String orderNo;
    /// <summary>
    /// 店铺ID
    /// </summary>
    @Field(value = "ShopID")
    private long shopID;
    /// <summary>
    /// 店铺名称
    /// </summary>
    @Field(value = "ShopName")
    private String shopName;
    /// <summary>
    /// 用户ID
    /// </summary>
    @Field(value = "UserID")
    private long userID;
    /// <summary>
    /// 用户昵称
    /// </summary>
    @Field(value = "NickName")
    private String nickName;
    /// <summary>
    /// 手机号
    /// </summary>
    @Field(value = "Mobile")
    private String mobile;
    /// <summary>
    /// 会员卡号
    /// </summary>
    @Field(value = "CardNo")
    private String cardNo;
    /// <summary>
    /// 会员卡等级ID
    /// </summary>
    @Field(value = "MallCardTypeID")
    private long mallCardTypeID;
    /// <summary>
    /// 会员卡名称
    /// </summary>
    @Field(value = "MallCardTitle")
    private String mallCardTitle;
    /// <summary>
    /// 第三方 交易流水号
    /// </summary>
    @Field(value = "TradeSerialNo")
    private String tradeSerialNo;
    /// <summary>
    /// 抵扣规则ID
    /// </summary>
    @Field(value = "RuleID")
    private long ruleID;

    @Field(value = "RuleName")
    private String ruleName;
    /// <summary>
    /// 消费金额
    /// </summary>
    @Field(value = "Amount")
    private double amount;
    /// <summary>
    /// 消耗积分
    /// </summary>
    @Field(value = "UseBonus")
    private double useBonus;
    /// <summary>
    /// 抵扣金额
    /// </summary>
    @Field(value = "DeductionAmount")
    private double deductionAmount;

    /// <summary>
    /// 抵现比例
    /// </summary>
    @Field(value = "CashInRatio")
    private double cashInRatio;

    /**
     * 撤销类型
     * 2: 整单撤销
     * 3: 部分撤销
     */
    @Field(value = "RefundType")
    private int refundType;

    /// <summary>
    /// 是否已退单
    /// </summary>
    @Field(value = "HasReturn")
    private boolean hasReturn;

    /// <summary>
    /// 积分调整单号 -关联唯一单号 RefID
    /// </summary>
    @Field(value = "ModifyBonusRefID")
    private String modifyBonusRefID;

    /// <summary>
    /// 积分回滚 -关联唯一单号 RefID
    /// </summary>
    @Field(value = "RollBackRefIDList")
    private List<String> rollBackRefIDList;//创建订单赋值

    /**
     * 记录状态
     * 0: 抵扣失败
     * 1: 抵扣成功
     * 2: 已撤销
     * 3: 部分撤销
     */
    @Field(value = "Status")
    private int status;

//    /**
//     * 日志
//     */
//    @Field(value = "Logs")
//    private List<OperateLog> logs;//创建订单记录

    /**
     * 原退单号
     */
    @Field(value = "ReturnOrderNo")
    private String returnOrderNo;

    /// <summary>
    /// 消耗积分
    /// </summary>
    @Field(value = "ReturnUseBonus")
    private double returnUseBonus;
    /// <summary>
    /// 抵扣金额
    /// </summary>
    @Field(value = "ReturnDeductionAmount")
    private double returnDeductionAmount;


    public String getReturnOrderNo() {
        return returnOrderNo;
    }

    public void setReturnOrderNo(String returnOrderNo) {
        this.returnOrderNo = returnOrderNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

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

    public long getMallCardTypeID() {
        return mallCardTypeID;
    }

    public void setMallCardTypeID(long mallCardTypeID) {
        this.mallCardTypeID = mallCardTypeID;
    }

    public String getMallCardTitle() {
        return mallCardTitle;
    }

    public void setMallCardTitle(String mallCardTitle) {
        this.mallCardTitle = mallCardTitle;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public double getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(double useBonus) {
        this.useBonus = useBonus;
    }

    public double getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(double deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public int getRefundType() {
        return refundType;
    }

    public void setRefundType(int refundType) {
        this.refundType = refundType;
    }

    public boolean isHasReturn() {
        return hasReturn;
    }

    public void setHasReturn(boolean hasReturn) {
        this.hasReturn = hasReturn;
    }

    public String getModifyBonusRefID() {
        return modifyBonusRefID;
    }

    public void setModifyBonusRefID(String modifyBonusRefID) {
        this.modifyBonusRefID = modifyBonusRefID;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

//    public List<OperateLog> getLogs() {
//        return logs;
//    }
//
//    public void setLogs(List<OperateLog> logs) {
//        this.logs = logs;
//    }

    public double getCashInRatio() {
        return cashInRatio;
    }

    public void setCashInRatio(double cashInRatio) {
        this.cashInRatio = cashInRatio;
    }

    public List<String> getRollBackRefIDList() {
        return rollBackRefIDList;
    }

    public void setRollBackRefIDList(List<String> rollBackRefIDList) {
        this.rollBackRefIDList = rollBackRefIDList;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public double getReturnUseBonus() {
        return returnUseBonus;
    }

    public void setReturnUseBonus(double returnUseBonus) {
        this.returnUseBonus = returnUseBonus;
    }

    public double getReturnDeductionAmount() {
        return returnDeductionAmount;
    }

    public void setReturnDeductionAmount(double returnDeductionAmount) {
        this.returnDeductionAmount = returnDeductionAmount;
    }
}
