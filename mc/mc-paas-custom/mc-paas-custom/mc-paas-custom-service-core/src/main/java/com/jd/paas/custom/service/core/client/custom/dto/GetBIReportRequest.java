package com.jd.paas.custom.service.core.client.custom.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-11-03
 */
public class GetBIReportRequest {
    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    private long mallId;
    /**
     * apiKey
     */
    @JsonProperty("ApiKey")
    private String apiKey;
    /**
     * 查询条件
     */
    @JsonProperty("Conditions")
    private List<BIConditionModel> conditions;
    /**
     * 排序
     */
    @JsonProperty("UsePage")
    private UsePageModel usePage;
    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime endTime;

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getApiKey() {
        return apiKey;
    }

    public void setApiKey(String apiKey) {
        this.apiKey = apiKey;
    }

    public List<BIConditionModel> getConditions() {
        return conditions;
    }

    public void setConditions(List<BIConditionModel> conditions) {
        this.conditions = conditions;
    }

    public UsePageModel getUsePage() {
        return usePage;
    }

    public void setUsePage(UsePageModel usePage) {
        this.usePage = usePage;
    }
}
