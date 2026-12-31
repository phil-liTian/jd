package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

public class ConsumerTask extends BaseGreenTask {

    /**
     * 写字楼用户每笔绿意值
     */
    @Field("OfficeSpaceGreenValue")
    private Integer officeSpaceGreenValue;

    /**
     * 活动商户
     */
    @Field("Shops")
    private List<ShopInfo> shops;
    /**
     * 每日绿意值上限
     */
    @Field("GreenValueLimitDay")
    private Integer greenValueLimitDay;
    /**
     * 每日笔数上限
     */
    @Field("TimesLimit")
    private Integer timesLimit;
    /**
     * 每日每店铺笔数上限
     */
    @Field("ShopTimesLimit")
    private Integer shopTimesLimit;

    public Integer getOfficeSpaceGreenValue() {
        return officeSpaceGreenValue;
    }

    public void setOfficeSpaceGreenValue(Integer officeSpaceGreenValue) {
        this.officeSpaceGreenValue = officeSpaceGreenValue;
    }

    public List<ShopInfo> getShops() {
        return shops;
    }

    public void setShops(List<ShopInfo> shops) {
        this.shops = shops;
    }

    public Integer getGreenValueLimitDay() {
        return greenValueLimitDay;
    }

    public void setGreenValueLimitDay(Integer greenValueLimitDay) {
        this.greenValueLimitDay = greenValueLimitDay;
    }

    public Integer getTimesLimit() {
        return timesLimit;
    }

    public void setTimesLimit(Integer timesLimit) {
        this.timesLimit = timesLimit;
    }

    public Integer getShopTimesLimit() {
        return shopTimesLimit;
    }

    public void setShopTimesLimit(Integer shopTimesLimit) {
        this.shopTimesLimit = shopTimesLimit;
    }

    public static class ConsumerTaskReward{
        /**
         * 消费商户
         */
        @Field("ShopInfo")
        private ShopInfo shopInfo;
        @Field("ShopCode")
        private String shopCode;
        @Field("TradeSerialNo")
        private String tradeSerialNo;
        /**
         * 消费金额
         */
        @Field("Amount")
        private Double amount;
        @Field("TradeID")
        private String tradeID;
        @Field("TradeTime")
        private LocalDateTime tradeTime;

        public String getShopCode() {
            return shopCode;
        }

        public void setShopCode(String shopCode) {
            this.shopCode = shopCode;
        }

        public String getTradeSerialNo() {
            return tradeSerialNo;
        }

        public void setTradeSerialNo(String tradeSerialNo) {
            this.tradeSerialNo = tradeSerialNo;
        }

        public LocalDateTime getTradeTime() {
            return tradeTime;
        }

        public void setTradeTime(LocalDateTime tradeTime) {
            this.tradeTime = tradeTime;
        }

        public String getTradeID() {
            return tradeID;
        }

        public void setTradeID(String tradeID) {
            this.tradeID = tradeID;
        }

        public ShopInfo getShopInfo() {
            return shopInfo;
        }

        public void setShopInfo(ShopInfo shopInfo) {
            this.shopInfo = shopInfo;
        }

        public Double getAmount() {
            return amount;
        }

        public void setAmount(Double amount) {
            this.amount = amount;
        }
    }
}
