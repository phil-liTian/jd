package com.jd.mallcoo.autoupdate.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取升级指令响应DTO
 * @author liangjuntang
 */
public class UpgradeUpdateCommandDTO {
    /**
     * 更新指令ID
     */
    @JsonProperty("UpgradeUpdateCommandID")
    private Integer upgradeUpdateCommandId;

    /**
     * 客户表ID
     */
    @JsonProperty("UpgradeClientID")
    private String upgradeClientId;

    /**
     * 站点服务ID
     */
    @JsonProperty("UpgradeWebSiteServiceID")
    private String upgradeWebSiteServiceId;

    /**
     * 客户名称
     */
    @JsonProperty("UpgradeClientName")
    private String upgradeClientName;

    /**
     * 用户Key
     */
    @JsonProperty("UserKey")
    private String userKey;

    /**
     * 客户机器 对应有机器ID
     */
    @JsonProperty("ClientServiceID")
    private String clientServiceId;

    /**
     * 更新的版本ID
     */
    @JsonProperty("UpgradeClientUpdateVersionId")
    private Integer upgradeClientUpdateVersionId;

    /**
     * 更新的版本名称
     */
    @JsonProperty("UpgradeClientUpdateVersionName")
    private String upgradeClientUpdateVersionName;

    /**
     * 更新的版本地址
     */
    @JsonProperty("UpgradeClientUpdateVersionPackPath")
    private String upgradeClientUpdateVersionPackPath;

    /**
     * 指令备注
     */
    @JsonProperty("CommandRemark")
    private String commandRemark;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 是否始终拉取更新包
     */
    @JsonProperty("IsPullUpdatePage")
    private Boolean isPullUpdatePage;

    /**
     * 更新的配置文件ID集合
     */
    @JsonProperty("ConfigListIDs")
    private List<Integer> configListIds;

    /**
     * 是否停止WebSite服务
     */
    @JsonProperty("IsStopWebSiteService")
    private Boolean isStopWebSiteService;

    public Integer getUpgradeUpdateCommandId() {
        return upgradeUpdateCommandId;
    }

    public void setUpgradeUpdateCommandId(Integer upgradeUpdateCommandId) {
        this.upgradeUpdateCommandId = upgradeUpdateCommandId;
    }

    public String getUpgradeClientId() {
        return upgradeClientId;
    }

    public void setUpgradeClientId(String upgradeClientId) {
        this.upgradeClientId = upgradeClientId;
    }

    public String getUpgradeWebSiteServiceId() {
        return upgradeWebSiteServiceId;
    }

    public void setUpgradeWebSiteServiceId(String upgradeWebSiteServiceId) {
        this.upgradeWebSiteServiceId = upgradeWebSiteServiceId;
    }

    public String getUpgradeClientName() {
        return upgradeClientName;
    }

    public void setUpgradeClientName(String upgradeClientName) {
        this.upgradeClientName = upgradeClientName;
    }

    public String getUserKey() {
        return userKey;
    }

    public void setUserKey(String userKey) {
        this.userKey = userKey;
    }

    public String getClientServiceId() {
        return clientServiceId;
    }

    public void setClientServiceId(String clientServiceId) {
        this.clientServiceId = clientServiceId;
    }

    public Integer getUpgradeClientUpdateVersionId() {
        return upgradeClientUpdateVersionId;
    }

    public void setUpgradeClientUpdateVersionId(Integer upgradeClientUpdateVersionId) {
        this.upgradeClientUpdateVersionId = upgradeClientUpdateVersionId;
    }

    public String getUpgradeClientUpdateVersionName() {
        return upgradeClientUpdateVersionName;
    }

    public void setUpgradeClientUpdateVersionName(String upgradeClientUpdateVersionName) {
        this.upgradeClientUpdateVersionName = upgradeClientUpdateVersionName;
    }

    public String getUpgradeClientUpdateVersionPackPath() {
        return upgradeClientUpdateVersionPackPath;
    }

    public void setUpgradeClientUpdateVersionPackPath(String upgradeClientUpdateVersionPackPath) {
        this.upgradeClientUpdateVersionPackPath = upgradeClientUpdateVersionPackPath;
    }

    public String getCommandRemark() {
        return commandRemark;
    }

    public void setCommandRemark(String commandRemark) {
        this.commandRemark = commandRemark;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Boolean getPullUpdatePage() {
        return isPullUpdatePage;
    }

    public void setPullUpdatePage(Boolean pullUpdatePage) {
        isPullUpdatePage = pullUpdatePage;
    }

    public List<Integer> getConfigListIds() {
        return configListIds;
    }

    public void setConfigListIds(List<Integer> configListIds) {
        this.configListIds = configListIds;
    }

    public Boolean getStopWebSiteService() {
        return isStopWebSiteService;
    }

    public void setStopWebSiteService(Boolean stopWebSiteService) {
        isStopWebSiteService = stopWebSiteService;
    }

    @Override
    public String toString() {
        return "UpgradeUpdateCommandDTO{" +
                "upgradeUpdateCommandId=" + upgradeUpdateCommandId +
                ", upgradeClientId='" + upgradeClientId + '\'' +
                ", upgradeWebSiteServiceId='" + upgradeWebSiteServiceId + '\'' +
                ", upgradeClientName='" + upgradeClientName + '\'' +
                ", userKey='" + userKey + '\'' +
                ", clientServiceId='" + clientServiceId + '\'' +
                ", upgradeClientUpdateVersionId=" + upgradeClientUpdateVersionId +
                ", upgradeClientUpdateVersionName='" + upgradeClientUpdateVersionName + '\'' +
                ", upgradeClientUpdateVersionPackPath='" + upgradeClientUpdateVersionPackPath + '\'' +
                ", commandRemark='" + commandRemark + '\'' +
                ", createTime=" + createTime +
                ", isPullUpdatePage=" + isPullUpdatePage +
                ", configListIds=" + configListIds +
                ", isStopWebSiteService=" + isStopWebSiteService +
                '}';
    }
}
