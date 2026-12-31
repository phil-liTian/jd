package com.jd.mallcoo.custom.core.client.user.dto;

import java.time.LocalDateTime;
import java.util.List;

public class GetConsumeOrderModel {
    //
    // 摘要:
    //     内部交易单号
    public String TradeID;

    //
    // 摘要:
    //     会员卡No
    public String CardNo;

    //
    // 摘要:
    //     用户手机
    public String Mobile;

    //
    // 摘要:
    //     商家ID
    public Long ShopID;

    //
    // 摘要:
    //     交易时间
    public String TradeTime;

    //
    // 摘要:
    //     消费金额
    public double Amount;

    //
    // 摘要:
    //     当前可退金额
    public double RealAmount;

    //
    // 摘要:
    //     消费积分
    public double Bonus;

    //
    // 摘要:
    //     当前可退积分
    public double RealBonus;

    //
    // 摘要:
    //     退货历史记录
    public List<ReturnBonusHistoryModel> ReturnHistoryList;

    public static class ReturnBonusHistoryModel
    {
        //
        // 摘要:
        //     退货ID
        public long ID;

        //
        // 摘要:
        //     退货时间
        public LocalDateTime ReturnTime;

        //
        // 摘要:
        //     退货金额
        public double ReturnAmount;

        //
        // 摘要:
        //     扣除消费积分
        public double ComsumeBonus;

        //
        // 摘要:
        //     实际扣除积分
        public double RealBonus;

        //
        // 摘要:
        //     积分差价
        public double BonusAmountDifference;

        //
        // 摘要:
        //     外部退货单号
        public String ReturnSerialNo;
    }

}
