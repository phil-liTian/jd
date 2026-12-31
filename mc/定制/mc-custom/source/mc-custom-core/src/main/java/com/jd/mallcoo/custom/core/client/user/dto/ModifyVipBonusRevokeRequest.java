package com.jd.mallcoo.custom.core.client.user.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-03-11
 */
public  class ModifyVipBonusRevokeRequest {
    /**
     *  应用渠道ID
     */
    private String appChannelID ;

    /**
     * 应用渠道名称
      */ 
    private String appChannelName ;

    /**
     * 业务来源ID{开放平台：1}
     */
    private int businessSourceID ;

    /**
     * 业务来源自定义数据
     */
    private String businessSourceData ;

    /**
     *  商场ID
      */  
    private long mallID ;

    /**
     *  用户ID
     */
    private long userID ;

    /**
     *   关联唯一单号
     */
    private String refID ;

    /**
     * 积分动作
     */
    private int bonusAction ;

    /**
     * 积分回滚单号
     */
    private String rollBackRefID ;

    /**
     *  回滚积分值{集团crm支持部分回滚，可传值,减传负值，加传正值}
     */
    private double bonus ;

    private String other;
    private String reason;

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getAppChannelID() {
        return appChannelID;
    }

    public void setAppChannelID(String appChannelID) {
        this.appChannelID = appChannelID;
    }

    public String getAppChannelName() {
        return appChannelName;
    }

    public void setAppChannelName(String appChannelName) {
        this.appChannelName = appChannelName;
    }

    public int getBusinessSourceID() {
        return businessSourceID;
    }

    public void setBusinessSourceID(int businessSourceID) {
        this.businessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public int getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(int bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getRollBackRefID() {
        return rollBackRefID;
    }

    public void setRollBackRefID(String rollBackRefID) {
        this.rollBackRefID = rollBackRefID;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }
}
