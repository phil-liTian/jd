package com.jd.mallcoo.open.contract.mpapi;

public class GetApiConfigListPageRequest extends BasePageRequest {

    private String publishDateTimeStart;
    private String publishDateTimeEnd;
    private String firstOnlineDateTimeStart;
    private String firstOnlineDateTimeEnd;
    private String apiName;
    private Integer bizId;
    private Integer requestType;
    private Integer status;
    private Integer useType;
    private String updator;
    // 外部请求地址
    private String apiUrl;

    public String getPublishDateTimeStart() {
        return publishDateTimeStart;
    }

    public void setPublishDateTimeStart(String publishDateTimeStart) {
        this.publishDateTimeStart = publishDateTimeStart;
    }

    public String getPublishDateTimeEnd() {
        return publishDateTimeEnd;
    }

    public void setPublishDateTimeEnd(String publishDateTimeEnd) {
        this.publishDateTimeEnd = publishDateTimeEnd;
    }

    public String getFirstOnlineDateTimeStart() {
        return firstOnlineDateTimeStart;
    }

    public void setFirstOnlineDateTimeStart(String firstOnlineDateTimeStart) {
        this.firstOnlineDateTimeStart = firstOnlineDateTimeStart;
    }

    public String getFirstOnlineDateTimeEnd() {
        return firstOnlineDateTimeEnd;
    }

    public void setFirstOnlineDateTimeEnd(String firstOnlineDateTimeEnd) {
        this.firstOnlineDateTimeEnd = firstOnlineDateTimeEnd;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public Integer getBizId() {
        return bizId;
    }

    public void setBizId(Integer bizId) {
        this.bizId = bizId;
    }

    public Integer getRequestType() {
        return requestType;
    }

    public void setRequestType(Integer requestType) {
        this.requestType = requestType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getUseType() {
        return useType;
    }

    public void setUseType(Integer useType) {
        this.useType = useType;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public String getApiUrl() {
        return apiUrl;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }
}
