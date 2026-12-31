package com.jd.mallcoo.custom.contract.dto.xhj;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-06-24
 */
public class ExchangeRecordInfoDto {

    /**
     * id
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 猫酷积分
     */
    @JsonProperty("Bonus")
    private long bonus;
    /**
     * ThePoint积分
     */
    @JsonProperty("ThePoint")
    private long thePoint;
    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public long getThePoint() {
        return thePoint;
    }

    public void setThePoint(long thePoint) {
        this.thePoint = thePoint;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
