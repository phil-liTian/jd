package com.jd.mallcoo.custom.mp.contract.request.xjzx;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

import java.time.LocalDateTime;

/**
 * 新嘉中心 - 参与记录列表查询请求
 */
public class XJZXQRUpgradeRecordListRequest extends BasePageRequest {

    /**
     * 活动配置ID（可选）
     */
    @JsonProperty("ConfigID")
    private Long configID;

    /**
     * 是否已使用（可选）
     */
    @JsonProperty("IsUse")
    private Integer isUse;

    /**
     * 升级状态（可选）：1=待升级，2=已升级，3=无需升级，4=升级失败
     * 取值参考 {@link com.jd.mallcoo.custom.common.enums.xjzx.XJZXUpgradeStatusEnum}
     */
    @JsonProperty("UpgradeStatus")
    private Integer upgradeStatus;

    /**
     * 手机号（可选）
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    public Long getConfigID() {
        return configID;
    }

    public void setConfigID(Long configID) {
        this.configID = configID;
    }

    public Integer getIsUse() {
        return isUse;
    }

    public void setIsUse(Integer isUse) {
        this.isUse = isUse;
    }

    public Integer getUpgradeStatus() {
        return upgradeStatus;
    }

    public void setUpgradeStatus(Integer upgradeStatus) {
        this.upgradeStatus = upgradeStatus;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }
}