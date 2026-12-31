package com.jd.mallcoo.custom.mpcore.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class UserExpiredBonusPlanModel
{
    /**
     * 积分清零计划类型  1代表基础积分  2代表活动清零
     */
    @JsonProperty("ClearPlanType")
    private int ClearPlanType ;
    ///**
    // * 清零时间
    // */
    //@JsonProperty("ClearTime")
    //@JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    //private LocalDateTime ClearTime ;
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

    public int getClearPlanType() {
        return ClearPlanType;
    }

    public void setClearPlanType(int clearPlanType) {
        ClearPlanType = clearPlanType;
    }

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
