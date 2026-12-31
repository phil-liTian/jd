package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;



import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfo;

import java.time.LocalDateTime;
import java.util.List;

public class ConsumerTask extends BaseGreenTask {

    /**
     * 写字楼用户每笔绿意值
     */
    private Integer officeSpaceGreenValue;
    /**
     * 活动商户
     */
    private List<ShopInfo> shops;
    /**
     * 每日绿意值上限
     */
    private Integer greenValueLimitDay;
    /**
     * 每日笔数上限
     */
    private Integer timesLimit;
    /**
     * 每日每店铺笔数上限
     */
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

    @Override
    public String validate() {
        if(getGreenValue()==null||getGreenValue()<=0){
            return "奖励绿意值不能为空";
        }
        if(officeSpaceGreenValue==null||officeSpaceGreenValue<=0){
            return "奖励绿意值不能为空";
        }
        if(shops==null|| shops.isEmpty()){
            return "请选择商户";
        }
        if(greenValueLimitDay==null||greenValueLimitDay<=0){
            return "每日绿意值上限不能为空";
        }
        if(timesLimit==null||timesLimit<=0){
            return "每日消费笔数上限不能为空";
        }
        if(shopTimesLimit==null||shopTimesLimit<=0){
            return "每日每店铺消费笔数上限不能为空";
        }
        return super.validate();
    }

    public static class ConsumerTaskReward implements IGreenDetail {
        /**
         * 消费商户
         */

        private ShopInfo shopInfo;
        /**
         * 消费金额
         */
        private String shopCode;
        private String tradeSerialNo;

        private Double amount;

        private String tradeID;
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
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

        @Override
        public String Description() {
            return String.format("%s在%s消费%f元", DateTimeUtil.getLocalDateTimeToStr(tradeTime, null), shopInfo.getName(), amount);
        }
    }
}
