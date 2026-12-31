package com.jd.mallcoo.custom.mp.contract.dto.yubei;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.request.yubei.UpdatePunchInConfigRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-07-06
 */
public class PunchInConfigDto {
    @JsonProperty("Id")
    private long id;
    /**
     * 打卡成功提示文案
     */
    @JsonProperty("PunchInSuccessTip")
    private String  punchInSuccessTip;
    /**
     * 开启库存提醒
     */
    @JsonProperty("OpenStockReminder")
    private boolean openStockReminder;
    /**
     * 库存提醒
     */
    @JsonProperty("StockReminder")
    private UpdatePunchInConfigRequest.StockReminder stockReminder;

    /**
     * 库存提醒
     */
    public static class StockReminder
    {
        /**
         * 数量 -- 库存低于该值是即提醒对应人员
         * 券数量
         */
        @JsonProperty("Count")
        private int count ;

        /**
         * 人员手机号码(多个手机号码以逗号分割)
         */
        @JsonProperty("MobileList")
        private String mobileList ;

        /**
         * 触发提醒开始时间
         */
        @JsonProperty("StartHour")
        private int startHour ;

        /**
         * 结束提醒时间
         */
        @JsonProperty("EndHour")
        private int endHour ;

        public int getCount() {
            return count;
        }

        public void setCount(int count) {
            this.count = count;
        }

        public String getMobileList() {
            return mobileList;
        }

        public void setMobileList(String mobileList) {
            this.mobileList = mobileList;
        }

        public int getStartHour() {
            return startHour;
        }

        public void setStartHour(int startHour) {
            this.startHour = startHour;
        }

        public int getEndHour() {
            return endHour;
        }

        public void setEndHour(int endHour) {
            this.endHour = endHour;
        }
    }

    public String getPunchInSuccessTip() {
        return punchInSuccessTip;
    }

    public void setPunchInSuccessTip(String punchInSuccessTip) {
        this.punchInSuccessTip = punchInSuccessTip;
    }

    public boolean isOpenStockReminder() {
        return openStockReminder;
    }

    public void setOpenStockReminder(boolean openStockReminder) {
        this.openStockReminder = openStockReminder;
    }

    public UpdatePunchInConfigRequest.StockReminder getStockReminder() {
        return stockReminder;
    }

    public void setStockReminder(UpdatePunchInConfigRequest.StockReminder stockReminder) {
        this.stockReminder = stockReminder;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
