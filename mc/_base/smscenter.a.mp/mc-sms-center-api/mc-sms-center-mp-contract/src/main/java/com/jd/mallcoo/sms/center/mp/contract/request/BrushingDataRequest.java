package com.jd.mallcoo.sms.center.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2023-12-05
 */
public class BrushingDataRequest {
    /**
     * 查询条件
     */
    @JsonProperty("Query")
     private  Map<String,Object> query;
    /**
     * 更新
     */
    @JsonProperty("Update")
    private Map<String,Object> update;
    /**
     * 是否
     */
    @JsonProperty("IsUpsert")
    private boolean hasUpsert;

    public boolean isHasUpsert() {
        return hasUpsert;
    }

    public void setHasUpsert(boolean hasUpsert) {
        this.hasUpsert = hasUpsert;
    }

    public Map<String, Object> getQuery() {
        return query;
    }

    public void setQuery(Map<String, Object> query) {
        this.query = query;
    }

    public Map<String, Object> getUpdate() {
        return update;
    }

    public void setUpdate(Map<String, Object> update) {
        this.update = update;
    }
}
