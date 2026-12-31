package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class QueryRefundTxnPara extends XingHeBasePara{
    /**
     * 退货状态
     */
    @JsonProperty("Status")
    private String status;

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
     * 起始日期
     */
    @JsonProperty("DateFrom")
    private String dateFrom;

    /**
     * 终止日期
     */
    @JsonProperty("DateTo")
    private String dateTo;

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


    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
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
}
