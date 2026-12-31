package com.jd.mallcoo.custom.pojo.mongo.custom.yubei;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-07-05
 */
@Document(collection = "YuBeiPunchInConfig")
public class PunchInConfig extends BaseMallIdEntity {
    /**
     * 打卡成功提示文案
     */
     @Field(value = "PunchInSuccessTip")
     private String  punchInSuccessTip;
    /**
     * 开启库存提醒
     */
     @Field(value = "OpenStockReminder")
     private boolean openStockReminder;
    /**
     * 库存提醒
     */
     @Field(value = "StockReminder")
     private  StockReminder stockReminder;

    /**
     * 库存提醒
     */
    public static class StockReminder
    {
        /**
         * 数量 -- 库存低于该值是即提醒对应人员
         * 券数量
         */
        @Field(value = "Count")
        private int count ;

        /**
         * 人员手机号码(多个手机号码以逗号分割)
         */
        @Field(value = "MobileList")
        private String mobileList ;

        /**
         * 触发提醒开始时间
         */
        @Field(value = "StartHour")
        private int startHour ;

        /**
         * 结束提醒时间
         */
        @Field(value = "EndHour")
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

    public StockReminder getStockReminder() {
        return stockReminder;
    }

    public void setStockReminder(StockReminder stockReminder) {
        this.stockReminder = stockReminder;
    }
}
