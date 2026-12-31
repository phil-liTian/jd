package com.jd.mallcoo.custom.contract.dto.ifs;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.util.List;

public class ManZengDeduction implements ICustomValidate {
    /**
     * 商场ID long类型
     */
    public Long MallID;
    /**
     * 用户ID long类型
     */
    public Long UserID;
    /**
     * 满赠基础规则ID long类型
     */
    public Long IBRID;
    /**
     * 满赠详细规则ID long类型
     */
    public Long IARID;
    /**
     * 参与的小票集合 List<SmallTicket>类型
     */
    public List<SmallTicket> SmallTicketList;

    @Override
    public String validate() {
        return null;
    }

    public static class SmallTicket {
        /**
         * 内部交易流水
         * SP_UserCenter.ConsBonusHistory._id
         */
        public Long InnerID;
        /**
         * 内部交易流水号（SP_UserCenter.ConsBonusHistory.TradeID）
         */
        public String InnerSerialID;
        /**
         * 外部交易流水号（SP_UserCenter.ConsBonusHistory.TradeSerialNo）
         */
        public String OuterSerialID;
        /**
         * 消费商户ID（SP_UserCenter.ConsBonusHistory.ShopID）
         */
        public Long ShopID;
        /**
         * 商场ID
         */
        public Long MallID;
        /**
         * 消费金额（SP_UserCenter.ConsBonusHistory.RealAmount）
         */
        public Double Money;
        /**
         * 消费积分（SP_UserCenter.ConsBonusHistory.RealBonus）
         */
        public Long Bonus;
        /**
         * 交易时间（SP_UserCenter.ConsBonusHistory.TradeTime）
         */
        public String TradeTime;
    }
}
