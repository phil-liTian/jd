package com.jd.mallcoo.custom.mpcore.client.hui.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-07
 */
public class PromotionListModel {
    @JsonProperty("Count")
    private long count;

    @JsonProperty("PromotionList")
    private List<PromotionMPModel> data;

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }

    public List<PromotionMPModel> getData() {
        return data;
    }

    public void setData(List<PromotionMPModel> data) {
        this.data = data;
    }
}
