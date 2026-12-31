package com.jd.paas.custom.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class UserExpiredBonusResponse
{
    /**
     * 实际清零时间
     */
    private LocalDateTime realClearTime;

    /**
     * 清零时间
     */
    private LocalDateTime clearTime;
    /**
     * 清零积分
     */
    private double Bonus;


    /**
     * 清零详情
     */
    private List<ExpiredBonusDetailModel> expiredBonusDetails;

    public LocalDateTime getRealClearTime() {
        return realClearTime;
    }

    public void setRealClearTime(LocalDateTime realClearTime) {
        this.realClearTime = realClearTime;
    }

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }

    public double getBonus() {
        return Bonus;
    }

    public void setBonus(double bonus) {
        Bonus = bonus;
    }

    public List<ExpiredBonusDetailModel> getExpiredBonusDetails() {
        return expiredBonusDetails;
    }

    public void setExpiredBonusDetails(List<ExpiredBonusDetailModel> expiredBonusDetails) {
        this.expiredBonusDetails = expiredBonusDetails;
    }

    public static class ExpiredBonusDetailModel{

        /**
         * 清零时间
         */
        private LocalDateTime clearTime;
        /**
         * 清零积分
         */
        private double Bonus;

        public LocalDateTime getClearTime() {
            return clearTime;
        }

        public void setClearTime(LocalDateTime clearTime) {
            this.clearTime = clearTime;
        }

        public double getBonus() {
            return Bonus;
        }

        public void setBonus(double bonus) {
            Bonus = bonus;
        }
    }
}
