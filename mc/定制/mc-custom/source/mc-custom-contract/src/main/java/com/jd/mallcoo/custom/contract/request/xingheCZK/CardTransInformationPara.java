package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class CardTransInformationPara extends XingHeBasePara{
    /**
     * 卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 分页查询页码
     */
    @JsonProperty("Page")
    private String page;

    /**
     * 页面大小
     */
    @JsonProperty("PageSize")
    private String pageSize;

    /**
     * 起始日期
     */
    @JsonProperty("DateFrom")
    private String dateFrom;

    /**
     * 终止日期
     */
    @JsonProperty("DateTo")
    private String dateTo;

    /**
     * 查询类型
     */
    @JsonProperty("QueryType")
    private String queryType;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getPage() {
        return page;
    }

    public void setPage(String page) {
        this.page = page;
    }

    public String getPageSize() {
        return pageSize;
    }

    public void setPageSize(String pageSize) {
        this.pageSize = pageSize;
    }

    public String getDateFrom() {
        return dateFrom;
    }

    public void setDateFrom(String dateFrom) {
        this.dateFrom = dateFrom;
    }

    public String getDateTo() {
        return dateTo;
    }

    public void setDateTo(String dateTo) {
        this.dateTo = dateTo;
    }

    public String getQueryType() {
        return queryType;
    }

    public void setQueryType(String queryType) {
        this.queryType = queryType;
    }
}
