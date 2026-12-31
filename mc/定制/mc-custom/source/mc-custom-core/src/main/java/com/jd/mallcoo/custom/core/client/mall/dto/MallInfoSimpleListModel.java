package com.jd.mallcoo.custom.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-02-19
 */
public class MallInfoSimpleListModel {
    /**
     * 商场列表
     */
    @JsonProperty("List")
    private java.util.List<MallInfoSimpleModel> list;
    /**
     * 数量
     */
    @JsonProperty("Count")
    private long count;

    public List<MallInfoSimpleModel> getList() {
        return list;
    }

    public void setList(List<MallInfoSimpleModel> list) {
        this.list = list;
    }

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }
}
