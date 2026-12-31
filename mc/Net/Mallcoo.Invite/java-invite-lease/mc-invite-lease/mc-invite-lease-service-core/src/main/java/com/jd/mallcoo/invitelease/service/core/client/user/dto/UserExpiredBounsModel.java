package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-04-06
 */
public class UserExpiredBounsModel {

    @JsonProperty("Bonus")
    private double bonus;

    //
    // 摘要:
    //     积分到期时间（显示清零时间）
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @JsonProperty("ClearTime")
    private LocalDateTime clearTime;

    //
    // 摘要:
    //     实际清零时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @JsonProperty("RealClearTime")
    private LocalDateTime realClearTime ;

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }

    public LocalDateTime getRealClearTime() {
        return realClearTime;
    }

    public void setRealClearTime(LocalDateTime realClearTime) {
        this.realClearTime = realClearTime;
    }

    public static  class  ExpiredBounsDetail{
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        @JsonProperty("ClearTime")
        private LocalDateTime clearTime;

        //
        // 摘要:
        //     清零积分
        @JsonProperty("Bonus")
        private double bonus ;

        public LocalDateTime getClearTime() {
            return clearTime;
        }

        public void setClearTime(LocalDateTime clearTime) {
            this.clearTime = clearTime;
        }

        public double getBonus() {
            return bonus;
        }

        public void setBonus(double bonus) {
            this.bonus = bonus;
        }
    }
}
