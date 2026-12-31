package com.jd.mallcoo.custom.core.client.thirdapi.request;

import java.time.LocalDateTime;

public class GetBonusListParam extends BaseParam {
    /**
     * 查询信息
     */
    private String query;

    /**
     * 查询类型
     * 0:手机号
     * 1：会员卡号
     * 2：身份证
     * 3：显示卡号
     */
    private Integer queryType;

    /**
     * 查询会员方式
     */
    private QueryMode queryMode;

    /**
     * 开始时间
     */
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    private LocalDateTime endTime;

    /**
     * 分页大小(>0)
     */
    private int pageSize;

    /**
     * 分页(>0)
     */
    private int pageIndex;

    /**
     * 积分列表类型
     * /// Bonus Sale
     */
    private String bonusListType;

    /**
     * 渠道
     */
    private String channel;

    public String getQuery() {
        return query;
    }

    public void setQuery(String query) {
        this.query = query;
    }

    public Integer getQueryType() {
        return queryType;
    }

    public void setQueryType(Integer queryType) {
        this.queryType = queryType;
    }

    public QueryMode getQueryMode() {
        return queryMode;
    }

    public void setQueryMode(QueryMode queryMode) {
        this.queryMode = queryMode;
    }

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

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public String getBonusListType() {
        return bonusListType;
    }

    public void setBonusListType(String bonusListType) {
        this.bonusListType = bonusListType;
    }

    public String getChannel() {
        return channel;
    }

    public void setChannel(String channel) {
        this.channel = channel;
    }
}