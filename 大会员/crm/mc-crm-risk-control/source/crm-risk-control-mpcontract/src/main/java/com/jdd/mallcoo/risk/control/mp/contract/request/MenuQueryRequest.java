package com.jdd.mallcoo.risk.control.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
@ApiModel
public class MenuQueryRequest {
    /**
     * appid
     */
    @NotNull
    @JsonProperty("AppID")
    private Integer appId;
    /**
     * 站点id
     */
    @NotNull
    @JsonProperty("SiteID")
    private Integer siteId;
    /**
     * 集团id
     */
    @JsonProperty("GroupID")
    private Long groupId;
    /**
     * 项目id
     */
    @JsonProperty("MallID")
    private Long projectId;

    public Integer getAppId() {
        return appId;
    }

    public void setAppId(Integer appId) {
        this.appId = appId;
    }

    public Integer getSiteId() {
        return siteId;
    }

    public void setSiteId(Integer siteId) {
        this.siteId = siteId;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
