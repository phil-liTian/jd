package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

public class BaseGreenTask {

    /**
     * 完成任务奖励的绿意值
     */
    @Field("GreenValue")
    private Integer greenValue;

    public Integer getGreenValue() {
        return greenValue;
    }

    public void setGreenValue(Integer greenValue) {
        this.greenValue = greenValue;
    }


    public static class OtherReward{
        @Field("GreenValue")
        private Integer greenValue;
        @Field("Remark")
        private String remark;

        public Integer getGreenValue() {
            return greenValue;
        }

        public void setGreenValue(Integer greenValue) {
            this.greenValue = greenValue;
        }

        public String getRemark() {
            return remark;
        }

        public void setRemark(String remark) {
            this.remark = remark;
        }
    }
}
