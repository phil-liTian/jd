package com.jd.mallcoo.open.contract.mpapi.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class ApiNotifyListDTO {

    /**
     * 主键id
     */
    private long id;

    /**
     * 业务ID
     */
    private Integer bizId;

    /**
     * 业务
     */
    private String bizName;

    /**
     * 使用属性 1：标准；2：定制
     */
    private Integer useType;

    /**
     * 通知Code
     */
    private String code;

    /**
     * 通知名称
     */
    private String name;

    /**
     * 版本
     */
    private String version;

    /**
     * 文档id
     */
    private Long docId;

    /**
     * 首次上线时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime firstOnlineTime;

    /**
     * 记录更新者用户名
     */
    private String updator;

    /**
     * 记录更新时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;

    /**
     * 数据状态 0-待启用 1-预发布 2-已下架 3-已上线
     */
    private int status;

    /**
     * 是否在列表页展示。热更新关联记录不在列表页展示
     * true：隐藏 false：显示
     */
    private boolean hideFlag;

    /**
     * 热更新时原数据禁止编辑以及再次点击热更新
     */
    private boolean limitEditFlag;

    public long getId() {
        return this.id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Integer getBizId() {
        return this.bizId;
    }

    public void setBizId(Integer bizId) {
        this.bizId = bizId;
    }

    public String getBizName() {
        return this.bizName;
    }

    public void setBizName(String bizName) {
        this.bizName = bizName;
    }

    public Integer getUseType() {
        return this.useType;
    }

    public void setUseType(Integer useType) {
        this.useType = useType;
    }

    public String getName() {
        return this.name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getVersion() {
        return this.version;
    }

    public void setVersion(String version) {
        this.version = version;
    }

    public Long getDocId() {
        return this.docId;
    }

    public void setDocId(Long docId) {
        this.docId = docId;
    }

    public LocalDateTime getFirstOnlineTime() {
        return this.firstOnlineTime;
    }

    public void setFirstOnlineTime(LocalDateTime firstOnlineTime) {
        this.firstOnlineTime = firstOnlineTime;
    }

    public String getUpdator() {
        return this.updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return this.updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getStatus() {
        return this.status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public boolean getHideFlag() {
        return this.hideFlag;
    }

    public void setHideFlag(boolean hideFlag) {
        this.hideFlag = hideFlag;
    }

    public boolean getLimitEditFlag() {
        return this.limitEditFlag;
    }

    public void setLimitEditFlag(boolean limitEditFlag) {
        this.limitEditFlag = limitEditFlag;
    }

    public String getCode() {
        return this.code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
