package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 11:32
 */
public class PermissionDTO {

    /**
     * ID
     */
    @JsonProperty("ID")
    private long id;

    /**
     * 站点ID
     */
    @JsonProperty("SiteID")
    private long siteId;

    /**
     * 父权限ID
     */
    @JsonProperty("ParentID")
    private Long parentId;

    /**
     * 权限名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 描述
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 更新日期(数据同步依赖字段)
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private int status;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getSiteId() {
        return siteId;
    }

    public void setSiteId(long siteId) {
        this.siteId = siteId;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
        if (updateTime == null) {
            this.updateTime = LocalDateTime.of(2022, 1, 1, 0, 0, 0);
        }
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public PermissionDTO() {
        updateTime = LocalDateTime.of(2022, 1, 1, 0, 0, 0);
    }
}
