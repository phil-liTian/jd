package com.jd.mallcoo.custom.contract.response.hjenergy;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class GetInviteTaskDetailResponse {

    @ApiModelProperty(value = "任务ID")
    private long id;

    @ApiModelProperty(value = "任务编号")
    private String taskNo;

    @ApiModelProperty(value = "任务分类")
    private Integer taskClassification;

    @ApiModelProperty(value = "任务形式")
    private Integer taskForm;

    @ApiModelProperty(value = "任务类型")
    private Integer taskType;

    @ApiModelProperty(value = "任务名称")
    private String taskName;

    @ApiModelProperty(value = "任务图标")
    private String taskIcon;

    @ApiModelProperty(value = "任务标题")
    private String taskTitle;

    @ApiModelProperty(value = "任务副标题")
    private String taskSubTitle;

    @ApiModelProperty(value = "任务能量")
    private Integer taskEnergy;

    @ApiModelProperty(value = "任务限额次数")
    private Integer taskLimit;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间")
    private LocalDateTime createTime;

    @ApiModelProperty(value = "规则标题")
    private String ruleTitle;

    @ApiModelProperty(value = "规则描述")
    private String ruleDes;

    //region 分享配置
    @ApiModelProperty(value = "是否开启分享")
    private Boolean hasShare;

    @ApiModelProperty(value = "分享图片")
    private String shareImage;

    @ApiModelProperty(value = "分享标题")
    private String shareTitle;

    @ApiModelProperty(value = "分享内容")
    private String shareContent;
    //endregion

    //region 邀请奖励
    @ApiModelProperty(value = "被邀人奖励能量")
    private Integer beInviteEnergy;

    @ApiModelProperty(value = "被邀人限制奖励次数")
    private Integer beInviteLimit;
    //endregion


    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getTaskNo() {
        return taskNo;
    }

    public void setTaskNo(String taskNo) {
        this.taskNo = taskNo;
    }

    public Integer getTaskClassification() {
        return taskClassification;
    }

    public void setTaskClassification(Integer taskClassification) {
        this.taskClassification = taskClassification;
    }

    public Integer getTaskForm() {
        return taskForm;
    }

    public void setTaskForm(Integer taskForm) {
        this.taskForm = taskForm;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public String getTaskIcon() {
        return taskIcon;
    }

    public void setTaskIcon(String taskIcon) {
        this.taskIcon = taskIcon;
    }

    public String getTaskTitle() {
        return taskTitle;
    }

    public void setTaskTitle(String taskTitle) {
        this.taskTitle = taskTitle;
    }

    public String getTaskSubTitle() {
        return taskSubTitle;
    }

    public void setTaskSubTitle(String taskSubTitle) {
        this.taskSubTitle = taskSubTitle;
    }

    public Integer getTaskEnergy() {
        return taskEnergy;
    }

    public void setTaskEnergy(Integer taskEnergy) {
        this.taskEnergy = taskEnergy;
    }

    public Integer getTaskLimit() {
        return taskLimit;
    }

    public void setTaskLimit(Integer taskLimit) {
        this.taskLimit = taskLimit;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getRuleTitle() {
        return ruleTitle;
    }

    public void setRuleTitle(String ruleTitle) {
        this.ruleTitle = ruleTitle;
    }

    public String getRuleDes() {
        return ruleDes;
    }

    public void setRuleDes(String ruleDes) {
        this.ruleDes = ruleDes;
    }

    public Boolean getHasShare() {
        return hasShare;
    }

    public void setHasShare(Boolean hasShare) {
        this.hasShare = hasShare;
    }

    public String getShareImage() {
        return shareImage;
    }

    public void setShareImage(String shareImage) {
        this.shareImage = shareImage;
    }

    public String getShareTitle() {
        return shareTitle;
    }

    public void setShareTitle(String shareTitle) {
        this.shareTitle = shareTitle;
    }

    public String getShareContent() {
        return shareContent;
    }

    public void setShareContent(String shareContent) {
        this.shareContent = shareContent;
    }

    public Integer getBeInviteEnergy() {
        return beInviteEnergy;
    }

    public void setBeInviteEnergy(Integer beInviteEnergy) {
        this.beInviteEnergy = beInviteEnergy;
    }

    public Integer getBeInviteLimit() {
        return beInviteLimit;
    }

    public void setBeInviteLimit(Integer beInviteLimit) {
        this.beInviteLimit = beInviteLimit;
    }
}
