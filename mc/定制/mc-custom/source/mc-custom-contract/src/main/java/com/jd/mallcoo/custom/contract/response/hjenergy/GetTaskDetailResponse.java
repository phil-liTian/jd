package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetTaskDetailResponse extends GetTaskListResponse {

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

    @ApiModelProperty(value = "是否开启场内定位验证")
    private Boolean hasGPS;

    //region 任务描述 【步行、绑车牌、 缴费、拍照上传、绿色消费、签到】
    @ApiModelProperty(value = "任务描述")
    private String taskDes;

    @ApiModelProperty(value = "任务条件")
    private Integer taskConditions;

    //endregion

    //region 任务列表提示文案、提示文案、按钮文案、参考照片、背景照片【拍照上传 + 绿色消费】
    @ApiModelProperty(value = "任务列表提示文案")
    private String listPromptText;

    @ApiModelProperty(value = "拍照区/扫码区 文案")
    private String photoPromptText;

    @ApiModelProperty(value = "按钮文案")
    private String buttonPromptText;

    @ApiModelProperty(value = "参考照片")
    private String referencePhoto;


    @ApiModelProperty(value = "参考图片")
    private List<String> referencePhotoList;

    public List<String> getReferencePhotoList() {
        return referencePhotoList;
    }

    public void setReferencePhotoList(List<String> referencePhotoList) {
        this.referencePhotoList = referencePhotoList;
    }

    @ApiModelProperty(value = "背景照片 / 参考照片")
    private String referenceBackground;
    //endregion

    //region 绿色消费
    @ApiModelProperty(value = "消费金额兑换能量值的比例")
    private Double amountRatios;

    @ApiModelProperty(value = "能量值限额")
    private Integer energyLimit;
    //endregion

    //region 签到
    @ApiModelProperty(value = "连续签到天数")
    private Integer continuousSignIn;

    @ApiModelProperty(value = "连续签到额外能量")
    private Integer extraEnergy;
    //endregion

    //region 打卡点
    @ApiModelProperty(value = "打卡点列表")
    private List<CheckInPointModelDto> checkInPointList;
    //endregion

    //region 阅读
    @ApiModelProperty(value = "阅读管理页面")
    private List<ExternalTaskInfoModelDto> pageInfoList;
    //endregion

    //region 活动
    @ApiModelProperty(value = "活动信息列表")
    private List<ExternalTaskInfoModelDto> activityInfoList;
    //endregion

    @ApiModelProperty(value = "当前任务用户减碳总值：单位 kg")
    private double totalCarbonValue;
    @ApiModelProperty(value = "当前任务用户减碳次数")
    private double totalCarbonCount;

    public double getTotalCarbonValue() {
        return totalCarbonValue;
    }

    public void setTotalCarbonValue(double totalCarbonValue) {
        this.totalCarbonValue = totalCarbonValue;
    }

    public double getTotalCarbonCount() {
        return totalCarbonCount;
    }

    public void setTotalCarbonCount(double totalCarbonCount) {
        this.totalCarbonCount = totalCarbonCount;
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

    public Boolean getHasGPS() {
        return hasGPS;
    }

    public void setHasGPS(Boolean hasGPS) {
        this.hasGPS = hasGPS;
    }

    public String getTaskDes() {
        return taskDes;
    }

    public void setTaskDes(String taskDes) {
        this.taskDes = taskDes;
    }

    public Integer getTaskConditions() {
        return taskConditions;
    }

    public void setTaskConditions(Integer taskConditions) {
        this.taskConditions = taskConditions;
    }

    public String getListPromptText() {
        return listPromptText;
    }

    public void setListPromptText(String listPromptText) {
        this.listPromptText = listPromptText;
    }

    public String getPhotoPromptText() {
        return photoPromptText;
    }

    public void setPhotoPromptText(String photoPromptText) {
        this.photoPromptText = photoPromptText;
    }

    public String getButtonPromptText() {
        return buttonPromptText;
    }

    public void setButtonPromptText(String buttonPromptText) {
        this.buttonPromptText = buttonPromptText;
    }

    public String getReferencePhoto() {
        return referencePhoto;
    }

    public void setReferencePhoto(String referencePhoto) {
        this.referencePhoto = referencePhoto;
    }

    public String getReferenceBackground() {
        return referenceBackground;
    }

    public void setReferenceBackground(String referenceBackground) {
        this.referenceBackground = referenceBackground;
    }

    public Double getAmountRatios() {
        return amountRatios;
    }

    public void setAmountRatios(Double amountRatios) {
        this.amountRatios = amountRatios;
    }

    public Integer getEnergyLimit() {
        return energyLimit;
    }

    public void setEnergyLimit(Integer energyLimit) {
        this.energyLimit = energyLimit;
    }

    public Integer getContinuousSignIn() {
        return continuousSignIn;
    }

    public void setContinuousSignIn(Integer continuousSignIn) {
        this.continuousSignIn = continuousSignIn;
    }

    public Integer getExtraEnergy() {
        return extraEnergy;
    }

    public void setExtraEnergy(Integer extraEnergy) {
        this.extraEnergy = extraEnergy;
    }

    public List<CheckInPointModelDto> getCheckInPointList() {
        return checkInPointList;
    }

    public void setCheckInPointList(List<CheckInPointModelDto> checkInPointList) {
        this.checkInPointList = checkInPointList;
    }

    public List<ExternalTaskInfoModelDto> getPageInfoList() {
        return pageInfoList;
    }

    public void setPageInfoList(List<ExternalTaskInfoModelDto> pageInfoList) {
        this.pageInfoList = pageInfoList;
    }

    public List<ExternalTaskInfoModelDto> getActivityInfoList() {
        return activityInfoList;
    }

    public void setActivityInfoList(List<ExternalTaskInfoModelDto> activityInfoList) {
        this.activityInfoList = activityInfoList;
    }
}
