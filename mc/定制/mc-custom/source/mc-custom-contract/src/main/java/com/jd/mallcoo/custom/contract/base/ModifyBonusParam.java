package com.jd.mallcoo.custom.contract.base;

import java.time.LocalDateTime;

public class ModifyBonusParam {

    /**
     * 查询会员方式
     **/
    private QueryMode QueryMode;

    /**
     * 调整的积分
     **/
    private Double Bonus;

    /**
     * 调整原因
     **/
    private String Reason;

    /**
     * 金额
     **/
    private Double Amount;

    /**
     * 积分动作
     **/
    private Integer BonusAction;

    /**
     * 渠道
     **/
    private String Channel;

    /**
     * 交易流水号
     **/
    private String TradeSerialNo;

    /**
     * 其他：json格式{PromotionID:"1","CarNo":"车牌"}
     **/
    private String Other;

    /**
     * 备注
     **/
    private String Remark;

    /**
     * 交易时间
     **/
    private LocalDateTime BonusTime;


    /**
     * 业务来源ID{开放平台：1}
     **/
    private Integer BusinessSourceID;

    /**
     * 业务来源自定义数据
     **/
    private String BusinessSourceData;
    /**
     * 应用一级渠道
     **/
    private String Channel1;
    /**
     * 应用二级渠道
     **/
    private String Channel2;
    /**
     * 应用三级渠道
     **/
    private String Channel3;
    /**
     * 拓展渠道
     **/
    private String Expand;

    /**
     * 创建人ID
     **/
    private String CreatorID;

    /**
     * 创建人
     **/
    private String Creator;

    public QueryMode getQueryMode() {
        return QueryMode;
    }

    public void setQueryMode(QueryMode queryMode) {
        QueryMode = queryMode;
    }

    public Double getBonus() {
        return Bonus;
    }

    public void setBonus(Double bonus) {
        Bonus = bonus;
    }

    public String getReason() {
        return Reason;
    }

    public void setReason(String reason) {
        Reason = reason;
    }

    public Double getAmount() {
        return Amount;
    }

    public void setAmount(Double amount) {
        Amount = amount;
    }

    public Integer getBonusAction() {
        return BonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        BonusAction = bonusAction;
    }

    public String getChannel() {
        return Channel;
    }

    public void setChannel(String channel) {
        Channel = channel;
    }

    public String getTradeSerialNo() {
        return TradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        TradeSerialNo = tradeSerialNo;
    }

    public String getOther() {
        return Other;
    }

    public void setOther(String other) {
        Other = other;
    }

    public String getRemark() {
        return Remark;
    }

    public void setRemark(String remark) {
        Remark = remark;
    }

    public LocalDateTime getBonusTime() {
        return BonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        BonusTime = bonusTime;
    }

    public Integer getBusinessSourceID() {
        return BusinessSourceID;
    }

    public void setBusinessSourceID(Integer businessSourceID) {
        BusinessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return BusinessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        BusinessSourceData = businessSourceData;
    }

    public String getChannel1() {
        return Channel1;
    }

    public void setChannel1(String channel1) {
        Channel1 = channel1;
    }

    public String getChannel2() {
        return Channel2;
    }

    public void setChannel2(String channel2) {
        Channel2 = channel2;
    }

    public String getChannel3() {
        return Channel3;
    }

    public void setChannel3(String channel3) {
        Channel3 = channel3;
    }

    public String getExpand() {
        return Expand;
    }

    public void setExpand(String expand) {
        Expand = expand;
    }

    public String getCreatorID() {
        return CreatorID;
    }

    public void setCreatorID(String creatorID) {
        CreatorID = creatorID;
    }

    public String getCreator() {
        return Creator;
    }

    public void setCreator(String creator) {
        Creator = creator;
    }
}
