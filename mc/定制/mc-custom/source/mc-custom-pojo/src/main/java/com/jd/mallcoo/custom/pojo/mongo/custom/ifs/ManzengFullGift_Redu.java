package com.jd.mallcoo.custom.pojo.mongo.custom.ifs;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

public class ManzengFullGift_Redu extends BaseIDEntity {
    /**
     * 用户ID long类型
     */
    @Field("UserId")
    private Long userId;
    /**
     * 满赠基础规则ID long类型
     */
    @Field("Ibrid")
    private Long ibrid;
    /**
     * 满赠详细规则ID long类型
     */
    @Field("Iarid")
    private Long iarid;
    /**
     * 参与的小票集合 List<SmallTicket>类型
     */
    @Field("SmallTicketList")
    private List<SmallTicket> smallTicketList;
    @Field("Redu")
    private Double redu;
    @Field("IsSuccess")
    private Boolean isSuccess;

    public void setRedu(Double redu) {
        this.redu = redu;
    }

    public Boolean getIsSuccess() {
        return isSuccess;
    }

    public void setIsSuccess(Boolean success) {
        isSuccess = success;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getIbrid() {
        return ibrid;
    }

    public void setIbrid(Long ibrid) {
        this.ibrid = ibrid;
    }

    public Long getIarid() {
        return iarid;
    }

    public void setIarid(Long iarid) {
        this.iarid = iarid;
    }

    public List<SmallTicket> getSmallTicketList() {
        return smallTicketList;
    }

    public void setSmallTicketList(List<SmallTicket> smallTicketList) {
        this.smallTicketList = smallTicketList;
    }

    public double getRedu() {
        return redu;
    }

    public void setRedu(double redu) {
        this.redu = redu;
    }


    public static class SmallTicket {
        /**
         * 内部交易流水
         * SP_UserCenter.ConsBonusHistory._id
         */
        @Field("InnerID")
        private Long innerID;
        /**
         * 内部交易流水号（SP_UserCenter.ConsBonusHistory.TradeID）
         */
        @Field("InnerSerialID")
        private String innerSerialID;
        /**
         * 外部交易流水号（SP_UserCenter.ConsBonusHistory.TradeSerialNo）
         */
        @Field("OuterSerialID")
        private String outerSerialID;
        /**
         * 消费商户ID（SP_UserCenter.ConsBonusHistory.ShopID）
         */
        @Field("ShopID")
        private Long shopID;
        /**
         * 商场ID
         */
        @Field("MallID")
        private Long mallID;
        /**
         * 消费金额（SP_UserCenter.ConsBonusHistory.RealAmount）
         */
        @Field("Money")
        private Double money;
        /**
         * 消费积分（SP_UserCenter.ConsBonusHistory.RealBonus）
         */
        @Field("Bonus")
        private Long bonus;
        /**
         * 交易时间（SP_UserCenter.ConsBonusHistory.TradeTime）
         */
        @Field("TradeTime")
        private String tradeTime;

        public Long getInnerID() {
            return innerID;
        }

        public void setInnerID(Long innerID) {
            this.innerID = innerID;
        }

        public String getInnerSerialID() {
            return innerSerialID;
        }

        public void setInnerSerialID(String innerSerialID) {
            this.innerSerialID = innerSerialID;
        }

        public String getOuterSerialID() {
            return outerSerialID;
        }

        public void setOuterSerialID(String outerSerialID) {
            this.outerSerialID = outerSerialID;
        }

        public Long getShopID() {
            return shopID;
        }

        public void setShopID(Long shopID) {
            this.shopID = shopID;
        }

        public Long getMallID() {
            return mallID;
        }

        public void setMallID(Long mallID) {
            this.mallID = mallID;
        }

        public Double getMoney() {
            return money;
        }

        public void setMoney(Double money) {
            this.money = money;
        }

        public Long getBonus() {
            return bonus;
        }

        public void setBonus(Long bonus) {
            this.bonus = bonus;
        }

        public String getTradeTime() {
            return tradeTime;
        }

        public void setTradeTime(String tradeTime) {
            this.tradeTime = tradeTime;
        }
    }
}
