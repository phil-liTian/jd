package com.jd.mallcoo.custom.core.client.thirdapi.request;

/**
 * @Author penghaiqing3
 * @Date 2025/4/27 16:59
 * @Desc TODO
 */
public class ModifyUserBonusParam {
    /**
     * 查询ID
     */
    private String query;

    /**
     * 查询类型 0 手机号 1 卡id
     */
    private int queryType;


    /**
     * 查询模式
     */
    private QueryMode queryMode;

    /**
     * 积分数量
     */
    private double bonus;

    /**
     * 积分原因
     */
    private String reason;

    /**
     * 积分操作类型
     * 4表示积分换礼
     */
    private Integer bonusAction = 4;

    /**
     * 交易序列号
     */
    private String tradeSerialNo;

    /**
     * 备注
     */
    private String remark;

    /**
     * 积分时间
     */
    private String bonusTime;

    /**
     * 原因描述
     */
    private String reasonDesc;

    /**
     * 项目ID
     */
    private long mallID;

    public String getQuery() {
        return query;
    }

    public void setQuery(String query) {
        this.query = query;
    }

    public int getQueryType() {
        return queryType;
    }

    public void setQueryType(int queryType) {
        this.queryType = queryType;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(String bonusTime) {
        this.bonusTime = bonusTime;
    }

    public String getReasonDesc() {
        return reasonDesc;
    }

    public void setReasonDesc(String reasonDesc) {
        this.reasonDesc = reasonDesc;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
