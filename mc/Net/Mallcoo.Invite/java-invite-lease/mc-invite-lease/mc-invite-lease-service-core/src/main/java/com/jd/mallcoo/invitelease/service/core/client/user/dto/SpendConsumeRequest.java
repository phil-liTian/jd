package com.jd.mallcoo.invitelease.service.core.client.user.dto;

public class SpendConsumeRequest {

    public long MallID;
    public long UserID;
    public long ShopID;
    public String ShopCode;
    public double PayAmount;
    public String TradeSerialNo;
    public String TradeNO;
    public String DeviceID;
    public String TradeTime;
    public boolean IsComplate;

    /// 渠道（1：平安付线上支付，2：pos，3：猫酷Pos盒子，4：CRM后台，5：口碑线上支付，6：线下CRM）
    public int Channel;
    public int BonusChannel;
    public String Desc;
    public Object Other;
    public int OpreateUserID;
    public String OpreateUserName;
    public double TotalAmount;
    public double PromotionAmount;
    
}
