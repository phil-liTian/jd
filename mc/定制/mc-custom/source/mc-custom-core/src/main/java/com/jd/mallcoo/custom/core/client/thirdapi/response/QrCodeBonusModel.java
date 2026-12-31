package com.jd.mallcoo.custom.core.client.thirdapi.response;

public class QrCodeBonusModel {
    /// <summary>
    /// 业务code
    /// </summary>
    public int BusCode;
    /// <summary>
    /// 历史积分
    /// </summary>
    public double HistoryBonus;

    /// <summary>
    /// 添加的积分
    /// </summary>
    public double Bonus;

    /// <summary>
    /// 当前积分
    /// </summary>
    public double CurrentBonus;

    /// <summary>
    /// 会员卡当前卡等级ID
    /// </summary>
    public String CardTypeID;

    /// <summary>
    /// 基础消费积分
    /// </summary>
    public double BasicConsumeBonus;
}
