package com.jd.mallcoo.custom.contract.dto.bandao;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.math.BigDecimal;

/**
 * @author liuxiaoqing45
 * @date 2025-04-25
 */
public class ConsumeDto {

    public  ConsumeDto(){
        this.historyConsume=BigDecimal.ZERO;
        this.todayConsume=BigDecimal.ZERO;
    }
    /**
     *历史消费
     */
    @JsonProperty("HistoryConsume")
    private BigDecimal historyConsume;
    /**
     * 今日消费
     */
    @JsonProperty("TodayConsume")
    private BigDecimal todayConsume;
    /**
     * 总消费
     */
    @JsonProperty("AllConsume")
    private BigDecimal allConsume;

    public BigDecimal getHistoryConsume() {
        return historyConsume;
    }

    public void setHistoryConsume(BigDecimal historyConsume) {
        this.historyConsume = historyConsume;
    }

    public BigDecimal getTodayConsume() {
        return todayConsume;
    }

    public void setTodayConsume(BigDecimal todayConsume) {
        this.todayConsume = todayConsume;
    }

    public BigDecimal getAllConsume() {
        return this.historyConsume.add(this.todayConsume);
    }

    public void setAllConsume(BigDecimal allConsume) {
        this.allConsume = allConsume;
    }
}
