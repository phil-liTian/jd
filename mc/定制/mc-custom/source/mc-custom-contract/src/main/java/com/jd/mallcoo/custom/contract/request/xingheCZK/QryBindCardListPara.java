package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class QryBindCardListPara extends XingHeBasePara{
    /**
     * 钱包类型
     */
    @JsonProperty("CpType")
    private String cpType;

    /**
     * 是否分页
     */
    @JsonProperty("IsPager")
    private String isPager;

    /**
     * 页码
     */
    @JsonProperty("PageNo")
    private String pageNo;

    /**
     * 每页大小
     */
    @JsonProperty("PageSize")
    private String pageSize;

    /**
     * 是否查询过期红包、券
     */
    @JsonProperty("Expired")
    private String expired;

    /**
     * 券使用次数比较方向
     */
    @JsonProperty("TimesDir")
    private String timesDir;

    /**
     * 券使用次数
     */
    @JsonProperty("Times")
    private String times;

    /**
     * 失效卡
     */
    @JsonProperty("InvalidCard")
    private String invalidCard;

    public String getCpType() {
        return cpType;
    }

    public void setCpType(String cpType) {
        this.cpType = cpType;
    }

    public String getIsPager() {
        return isPager;
    }

    public void setIsPager(String isPager) {
        this.isPager = isPager;
    }

    public String getPageNo() {
        return pageNo;
    }

    public void setPageNo(String pageNo) {
        this.pageNo = pageNo;
    }

    public String getPageSize() {
        return pageSize;
    }

    public void setPageSize(String pageSize) {
        this.pageSize = pageSize;
    }

    public String getExpired() {
        return expired;
    }

    public void setExpired(String expired) {
        this.expired = expired;
    }

    public String getTimesDir() {
        return timesDir;
    }

    public void setTimesDir(String timesDir) {
        this.timesDir = timesDir;
    }

    public String getTimes() {
        return times;
    }

    public void setTimes(String times) {
        this.times = times;
    }

    public String getInvalidCard() {
        return invalidCard;
    }

    public void setInvalidCard(String invalidCard) {
        this.invalidCard = invalidCard;
    }
}
