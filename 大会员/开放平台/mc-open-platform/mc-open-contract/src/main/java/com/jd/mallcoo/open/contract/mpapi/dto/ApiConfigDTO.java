package com.jd.mallcoo.open.contract.mpapi.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

public class ApiConfigDTO {

    // 主键
    private Long id;

    // 业务
    private String bizName;

    // 使用属性 1：标准；2：定制
    private Integer useType;

    // 接口名称
    private String apiName;

    // 外部请求地址
    private String apiUrl;

    // 请求类型 1:Post;2:Get
    private Integer requestType;

    // 接口状态 0：待发布；1：已发布；2：已下架
    private int status;

    // 发布时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime publishTime;

    private String updator;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;

    // 文档中心 id
    private Long docId;

    // 首次上线时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime firstOnlineTime;

    // 热更新关联配置表id
    private Long refConfigID;

    // 是否展示 热更新数据默认展示已上线的那条，其它的隐藏；点击热更新记录再显示出所有历史版本
    private Boolean hideFlag;

    // 热更新时原数据禁止编辑以及再次点击热更新
    private Boolean limitEditFlag;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getBizName() {
        return bizName;
    }

    public void setBizName(String bizName) {
        this.bizName = bizName;
    }

    public Integer getUseType() {
        return useType;
    }

    public void setUseType(Integer useType) {
        this.useType = useType;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public Integer getRequestType() {
        return requestType;
    }

    public void setRequestType(Integer requestType) {
        this.requestType = requestType;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public LocalDateTime getPublishTime() {
        return publishTime;
    }

    public void setPublishTime(LocalDateTime publishTime) {
        this.publishTime = publishTime;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public String getApiUrl() {
        return apiUrl;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }

    public Long getDocId() {
        return docId;
    }

    public void setDocId(Long docId) {
        this.docId = docId;
    }

    public LocalDateTime getFirstOnlineTime() {
        return firstOnlineTime;
    }

    public void setFirstOnlineTime(LocalDateTime firstOnlineTime) {
        this.firstOnlineTime = firstOnlineTime;
    }

    public Long getRefConfigID() {
        return refConfigID;
    }

    public void setRefConfigID(Long refConfigID) {
        this.refConfigID = refConfigID;
    }

    public Boolean getHideFlag() {
        return hideFlag;
    }

    public void setHideFlag(Boolean hideFlag) {
        this.hideFlag = hideFlag;
    }

    public Boolean getLimitEditFlag() {
        return limitEditFlag;
    }

    public void setLimitEditFlag(Boolean limitEditFlag) {
        this.limitEditFlag = limitEditFlag;
    }
}
