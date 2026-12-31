package com.jd.mallcoo.custom.mp.contract.response.shjl;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.common.jsonDto.shjl.OnlineRetailersConfig;
import com.jd.mallcoo.custom.common.jsonDto.shjl.RegCardOrBonusPointsConfig;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/2/23
 * @description：
 */
public class QryTaskConfigPageRes extends BaseDto {

    /**
     * 任务名称类型
     */
    @ApiModelProperty(value = "任务名称类型")
    private Integer taskNameType;

    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    private String taskName;

    /**
     * 任务基本信息 json字符串  包括任务名称、奖励条件类型、奖励条件名称、任务单价、任务额度等
     * 根据任务名称类型 此字段信息不同
     */
    @ApiModelProperty(value = "任务基本信息")
    private String taskBaseInfo;

    @ApiModelProperty(value = "注册开卡、消费积分基本信息")
    private RegCardOrBonusPointsConfig regCardOrBonusPointsConfig;

    @ApiModelProperty(value = "电商基本信息")
    private OnlineRetailersConfig onlineRetailersConfig;

    @ApiModelProperty(value = "任务奖励")
    private String taskPriceStr;

    @ApiModelProperty(value = "任务额度")
    private String taskQuotaStr;

    /**
     * 任务周期开始时间
     */
    @ApiModelProperty(value = "任务周期开始时间")
    private LocalDateTime taskStartTime;

    private String taskStartTimeStr;

    /**
     * 任务周期结束时间
     */
    @ApiModelProperty(value = "任务周期结束时间")
    private LocalDateTime taskEndTime;

    private String taskEndTimeStr;

    @ApiModelProperty(value = "任务时间")
    private String taskTime;

    /**
     * 任务审核周期 每月几号
     */
    @ApiModelProperty(value = "任务审核周期")
    private Integer examineMonthDay;

    /**
     * 参与商家
     */
    @ApiModelProperty(value = "参与商家")
    private List<Long> storeIds;

    /**
     * 推广话术设置
     */
    @ApiModelProperty(value = "推广话术设置")
    private String spreadSpeech;

    /**
     * 任务步骤说明
     */
    @ApiModelProperty(value = "任务步骤说明")
    private String taskStep;

    /**
     * 推广海报底图
     */
    @ApiModelProperty(value = "推广海报底图")
    private String posterUrl;

    /**
     * 任务状态
     */
    @ApiModelProperty(value = "任务状态")
    private Integer taskEnableStatus;

    /**
     * 任务状态
     */
    @ApiModelProperty(value = "任务状态字符串")
    private String taskEnableStatusStr;

    @ApiModelProperty(value = "最后修改")
    private String lastUpdate;

    public String getTaskStartTimeStr() {
        return taskStartTimeStr;
    }

    public void setTaskStartTimeStr(String taskStartTimeStr) {
        this.taskStartTimeStr = taskStartTimeStr;
    }

    public String getTaskEndTimeStr() {
        return taskEndTimeStr;
    }

    public void setTaskEndTimeStr(String taskEndTimeStr) {
        this.taskEndTimeStr = taskEndTimeStr;
    }

    public RegCardOrBonusPointsConfig getRegCardOrBonusPointsConfig() {
        return regCardOrBonusPointsConfig;
    }

    public void setRegCardOrBonusPointsConfig(RegCardOrBonusPointsConfig regCardOrBonusPointsConfig) {
        this.regCardOrBonusPointsConfig = regCardOrBonusPointsConfig;
    }

    public OnlineRetailersConfig getOnlineRetailersConfig() {
        return onlineRetailersConfig;
    }

    public void setOnlineRetailersConfig(OnlineRetailersConfig onlineRetailersConfig) {
        this.onlineRetailersConfig = onlineRetailersConfig;
    }

    public List<Long> getStoreIds() {
        return storeIds;
    }

    public void setStoreIds(List<Long> storeIds) {
        this.storeIds = storeIds;
    }

    public String getSpreadSpeech() {
        return spreadSpeech;
    }

    public void setSpreadSpeech(String spreadSpeech) {
        this.spreadSpeech = spreadSpeech;
    }

    public String getTaskStep() {
        return taskStep;
    }

    public void setTaskStep(String taskStep) {
        this.taskStep = taskStep;
    }

    public String getPosterUrl() {
        return posterUrl;
    }

    public void setPosterUrl(String posterUrl) {
        this.posterUrl = posterUrl;
    }

    public String getLastUpdate() {
        return lastUpdate;
    }

    public void setLastUpdate(String lastUpdate) {
        this.lastUpdate = lastUpdate;
    }

    public String getTaskPriceStr() {
        return taskPriceStr;
    }

    public void setTaskPriceStr(String taskPriceStr) {
        this.taskPriceStr = taskPriceStr;
    }

    public String getTaskQuotaStr() {
        return taskQuotaStr;
    }

    public void setTaskQuotaStr(String taskQuotaStr) {
        this.taskQuotaStr = taskQuotaStr;
    }

    public String getTaskTime() {
        return taskTime;
    }

    public void setTaskTime(String taskTime) {
        this.taskTime = taskTime;
    }

    public Integer getTaskEnableStatus() {
        return taskEnableStatus;
    }

    public void setTaskEnableStatus(Integer taskEnableStatus) {
        this.taskEnableStatus = taskEnableStatus;
    }

    public String getTaskEnableStatusStr() {
        return taskEnableStatusStr;
    }

    public void setTaskEnableStatusStr(String taskEnableStatusStr) {
        this.taskEnableStatusStr = taskEnableStatusStr;
    }

    public Integer getTaskNameType() {
        return taskNameType;
    }

    public void setTaskNameType(Integer taskNameType) {
        this.taskNameType = taskNameType;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public String getTaskBaseInfo() {
        return taskBaseInfo;
    }

    public void setTaskBaseInfo(String taskBaseInfo) {
        this.taskBaseInfo = taskBaseInfo;
    }

    public LocalDateTime getTaskStartTime() {
        return taskStartTime;
    }

    public void setTaskStartTime(LocalDateTime taskStartTime) {
        this.taskStartTime = taskStartTime;
    }

    public LocalDateTime getTaskEndTime() {
        return taskEndTime;
    }

    public void setTaskEndTime(LocalDateTime taskEndTime) {
        this.taskEndTime = taskEndTime;
    }

    public Integer getExamineMonthDay() {
        return examineMonthDay;
    }

    public void setExamineMonthDay(Integer examineMonthDay) {
        this.examineMonthDay = examineMonthDay;
    }
}
