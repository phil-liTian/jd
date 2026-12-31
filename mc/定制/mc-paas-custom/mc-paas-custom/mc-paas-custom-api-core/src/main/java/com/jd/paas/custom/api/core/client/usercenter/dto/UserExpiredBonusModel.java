package com.jd.paas.custom.api.core.client.usercenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class UserExpiredBonusModel
{
    /**
     * 实际清零时间
     */
    @JsonProperty("RealClearTime")
    private String realClearTimeStr ;

    /**
     * 清零时间
     */
    @JsonProperty("ClearTime")
    private String clearTimeStr ;
    /**
     * 清零积分
     */
    @JsonProperty("Bonus")
    private double Bonus ;


    /**
     * 清零详情
     */
    @JsonProperty("ExpiredBounsDetails")
    private List<ExpiredBonusDetail> expiredBounsDetails;


    public LocalDateTime getClearTime() {
        // 定义两种格式
        DateTimeFormatter formatterWithT = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss");
        DateTimeFormatter formatterWithoutT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        try {
            // 尝试第一种格式
            return LocalDateTime.parse(clearTimeStr, formatterWithT);
        } catch (DateTimeParseException e) {
            // 如果失败，尝试第二种格式
            return LocalDateTime.parse(clearTimeStr, formatterWithoutT);
        }
    }

    public LocalDateTime getRealClearTime() {
        // 定义两种格式
        DateTimeFormatter formatterWithT = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss");
        DateTimeFormatter formatterWithoutT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        try {
            // 尝试第一种格式
            return LocalDateTime.parse(realClearTimeStr, formatterWithT);
        } catch (DateTimeParseException e) {
            // 如果失败，尝试第二种格式
            return LocalDateTime.parse(realClearTimeStr, formatterWithoutT);
        }
    }

    public String getClearTimeStr() {
        return clearTimeStr;
    }

    public void setClearTimeStr(String clearTimeStr) {
        this.clearTimeStr = clearTimeStr;
    }

    public String getRealClearTimeStr() {
        return realClearTimeStr;
    }

    public void setRealClearTimeStr(String realClearTimeStr) {
        this.realClearTimeStr = realClearTimeStr;
    }

    public double getBonus() {
        return Bonus;
    }

    public void setBonus(double bonus) {
        Bonus = bonus;
    }

    public List<ExpiredBonusDetail> getExpiredBounsDetails() {
        return expiredBounsDetails;
    }

    public void setExpiredBounsDetails(List<ExpiredBonusDetail> expiredBounsDetails) {
        this.expiredBounsDetails = expiredBounsDetails;
    }

    public static class ExpiredBonusDetail{

        /**
         * 清零时间
         */
        @JsonProperty("ClearTime")
        private String clearTimeStr;
        /**
         * 清零积分
         */
        @JsonProperty("Bonus")
        private double Bonus;

        public LocalDateTime getClearTime() {
            // 定义两种格式
            DateTimeFormatter formatterWithT = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss");
            DateTimeFormatter formatterWithoutT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            try {
                // 尝试第一种格式
                return LocalDateTime.parse(clearTimeStr, formatterWithT);
            } catch (DateTimeParseException e) {
                // 如果失败，尝试第二种格式
                return LocalDateTime.parse(clearTimeStr, formatterWithoutT);
            }
        }

        public String getClearTimeStr() {
            return clearTimeStr;
        }

        public void setClearTimeStr(String clearTimeStr) {
            this.clearTimeStr = clearTimeStr;
        }

        public double getBonus() {
            return Bonus;
        }

        public void setBonus(double bonus) {
            Bonus = bonus;
        }
    }
}
