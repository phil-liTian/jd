package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;


import com.jd.mallcoo.custom.contract.base.ShopInfoDto;

import java.util.List;

public class ConsumerTask extends BaseGreenTask {

    /**
     * 写字楼用户每笔绿意值
     */
    
    private Integer officeSpaceGreenValue;

    /**
     * 活动商户
     */
    
    private List<ShopInfoDto> shops;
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
    private ConsumerTaskReward reward;

    public Integer getOfficeSpaceGreenValue() {
        return officeSpaceGreenValue;
    }

    public void setOfficeSpaceGreenValue(Integer officeSpaceGreenValue) {
        this.officeSpaceGreenValue = officeSpaceGreenValue;
    }

    public List<ShopInfoDto> getShops() {
        return shops;
    }

    public void setShops(List<ShopInfoDto> shops) {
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

    public ConsumerTaskReward getReward() {
        return reward;
    }

    public void setReward(ConsumerTaskReward reward) {
        this.reward = reward;
    }

    public static class ConsumerTaskReward{


        private Long recipient;

        public Long getRecipient() {
            return recipient;
        }

        public void setRecipient(Long recipient) {
            this.recipient = recipient;
        }
    }
}
