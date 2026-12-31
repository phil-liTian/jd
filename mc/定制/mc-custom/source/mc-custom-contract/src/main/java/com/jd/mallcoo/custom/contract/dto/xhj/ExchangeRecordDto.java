package com.jd.mallcoo.custom.contract.dto.xhj;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-06-25
 */
public class ExchangeRecordDto {

    /**
     * 兑换总额
     */
    @JsonProperty("ThePoint")
    private long thePoint;

    /**
     * 兑换记录
     */
    @JsonProperty("Records")
    private List<ExchangeRecordInfoDto> records;

    public long getThePoint() {
        return thePoint;
    }

    public void setThePoint(long thePoint) {
        this.thePoint = thePoint;
    }

    public List<ExchangeRecordInfoDto> getRecords() {
        return records;
    }

    public void setRecords(List<ExchangeRecordInfoDto> records) {
        this.records = records;
    }
}
