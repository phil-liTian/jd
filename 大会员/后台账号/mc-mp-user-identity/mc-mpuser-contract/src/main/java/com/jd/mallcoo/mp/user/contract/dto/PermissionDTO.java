package com.jd.mallcoo.mp.user.contract.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 11:32
 */
@Data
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

    public PermissionDTO() {
        this.updateTime = LocalDateTime.now();
    }
}
