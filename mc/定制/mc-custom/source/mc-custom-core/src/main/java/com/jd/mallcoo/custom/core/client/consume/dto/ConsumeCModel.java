package com.jd.mallcoo.custom.core.client.consume.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-25
 */
public class ConsumeCModel {

    /**
     * 总条数
     */
    @ApiModelProperty(value = "总条数", name = "count")
    @JsonProperty("Count")
    private long count;

    /**
     * 记录明细
     */
    @ApiModelProperty(value = "记录明细", name = "consumeHistoryList")
    @JsonProperty("ConsumeHistoryList")
    private List<ConsumeHistoryModel> consumeHistoryList;

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }

    public List<ConsumeHistoryModel> getConsumeHistoryList() {
        return consumeHistoryList;
    }

    public void setConsumeHistoryList(List<ConsumeHistoryModel> consumeHistoryList) {
        this.consumeHistoryList = consumeHistoryList;
    }
}
