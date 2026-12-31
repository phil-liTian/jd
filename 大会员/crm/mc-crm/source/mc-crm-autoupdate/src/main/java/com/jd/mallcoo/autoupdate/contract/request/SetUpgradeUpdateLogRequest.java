package com.jd.mallcoo.autoupdate.contract.request;

import com.alibaba.fastjson.annotation.JSONField;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * 通知升级任务完成情况Request
 *
 * @author liangjuntang
 */
public class SetUpgradeUpdateLogRequest implements BaseRequest {
    /**
     * 更新指令ID
     */
    @JSONField(ordinal = 0)
    private Integer upgradeUpdateCommandId;

    /**
     * 客户表ID
     */
    @JSONField(ordinal = 1)
    private String upgradeClientId;

    /**
     * 用户Key
     */
    @JSONField(ordinal = 2)
    private String userKey;

    /**
     * 更新备注
     */
    @JSONField(ordinal = 3)
    private String updateRemark;

    /**
     * 是否更新成功
     */
    @JSONField(ordinal = 4)
    @JsonProperty("isUpdateSucceed")
    private Boolean isUpdateSucceed;

    /**
     * 客户机器 对应有机器ID，机器名称等字段，客户端是否收到指令
     */
    @JSONField(ordinal = 5)
    private String clientServiceId;

    /**
     * 升级更新时间
     */
    @JSONField(ordinal = 6)
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime upgradeUpdateTime;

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

    public String getUserKey() {
        return userKey;
    }

    public void setUserKey(String userKey) {
        this.userKey = userKey;
    }

    public String getUpdateRemark() {
        return updateRemark;
    }

    public void setUpdateRemark(String updateRemark) {
        this.updateRemark = updateRemark;
    }

    public Boolean getUpdateSucceed() {
        return isUpdateSucceed;
    }

    public void setUpdateSucceed(Boolean updateSucceed) {
        isUpdateSucceed = updateSucceed;
    }

    public String getClientServiceId() {
        return clientServiceId;
    }

    public void setClientServiceId(String clientServiceId) {
        this.clientServiceId = clientServiceId;
    }

    public LocalDateTime getUpgradeUpdateTime() {
        return upgradeUpdateTime;
    }

    public void setUpgradeUpdateTime(LocalDateTime upgradeUpdateTime) {
        this.upgradeUpdateTime = upgradeUpdateTime;
    }
}
