package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskFormEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskTypeEnum;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class TaskConfigResponse extends BaseDto {

    @ApiModelProperty(value = "任务编号")
    private String taskNo;

    @ApiModelProperty(value = "任务分类")
    private Integer taskClassification;
    @ApiModelProperty(value = "任务分类描述")
    private String taskClassificationDes;

    @ApiModelProperty(value = "任务名称")
    private String taskName;

    @ApiModelProperty(value = "任务图标")
    private String taskIcon;

    @ApiModelProperty(value = "任务标题")
    private String taskTitle;

    @ApiModelProperty(value = "任务副标题")
    private String taskSubTitle;

    @ApiModelProperty(value = "规则标题")
    private String ruleTitle;

    @ApiModelProperty(value = "规则描述")
    private String ruleDes;

    @ApiModelProperty(value = "任务形式")
    private Integer taskForm;
    @ApiModelProperty(value = "任务形式描述")
    private String taskFormDes;

    @ApiModelProperty(value = "任务类型")
    private Integer taskType;
    @ApiModelProperty(value = "任务类型描述")
    private String taskTypeDes;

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
//    @ApiModelProperty(value = "邀请人奖励能量")
//    private Integer inviteEnergy;
//
//    @ApiModelProperty(value = "邀请人限制奖励次数")
//    private Integer inviteLimit;

    @ApiModelProperty(value = "被邀人奖励能量")
    private Integer beInviteEnergy;

    @ApiModelProperty(value = "被邀人限制奖励次数")
    private Integer beInviteLimit;
    //endregion

    @ApiModelProperty(value = "是否开启场内定位验证")
    private Boolean hasGPS;

    //region 任务描述 【步行、绑车牌、缴费、拍照上传、绿色消费、签到】
    @ApiModelProperty(value = "任务描述")
    private String taskDes;

    @ApiModelProperty(value = "任务条件，例如：多少步")
    private Integer taskConditions;

    @ApiModelProperty(value = "任务奖励能量")
    private Integer taskEnergy;

    @ApiModelProperty(value = "任务限额次数")
    private Integer taskLimit;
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

    @ApiModelProperty(value = "背景照片 / 参考照片2")
    private String referenceBackground;
    //endregion

    //region 绿色消费
    @ApiModelProperty(value = "消费金额兑换能量值的比例")
    private Double amountRatios;

    @ApiModelProperty(value = "能量值限额，单次最多可获得多少能量值")
    private Integer energyLimit;


    /**
     * 积分商户 消费金额兑换能量值的比例
     */
    @ApiModelProperty(value = "积分商户 消费金额兑换能量值的比例")
    private Double shopAmountRatios;
    /**
     * 积分商户 能量值限额
     * 单次最多可获得多少能量值
     */
    @ApiModelProperty(value = "积分商户 能量值限额")
    private Integer shopEnergyLimit;
    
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

    @ApiModelProperty(value = "任务状态")
    private Integer taskStatus;
    private String taskStatusDes;

    @ApiModelProperty(value = "权重")
    private Integer rank;

    @ApiModelProperty(value = "门店每日任务上限次数")
    private Integer shopLimit;


    @ApiModelProperty(value = "参考图片")
    private List<String> referencePhotoList;


    @ApiModelProperty(value = "每人每周任务上限")
    private Integer weekLimit;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "Url")
    private String url;

    @ApiModelProperty(value = "SysID")
    private String sysID;

    /**
     * 组件描述
     */
    @ApiModelProperty(value = "SysDesc")
    private String sysDesc;

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }

    public String getSysDesc() {
        return sysDesc;
    }

    public void setSysDesc(String sysDesc) {
        this.sysDesc = sysDesc;
    }

    public Integer getWeekLimit() {
        return weekLimit;
    }

    public void setWeekLimit(Integer weekLimit) {
        this.weekLimit = weekLimit;
    }

    public List<String> getReferencePhotoList() {
        return referencePhotoList;
    }

    public void setReferencePhotoList(List<String> referencePhotoList) {
        this.referencePhotoList = referencePhotoList;
    }

    public Integer getShopLimit() {
        return shopLimit;
    }

    public void setShopLimit(Integer shopLimit) {
        this.shopLimit = shopLimit;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
        if(rank == null){
            this.rank = 0;
        }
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
        if(taskClassification != null){
            this.taskClassificationDes = TaskClassificationEnum.getDesc(taskClassification);
        }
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

    public Integer getTaskForm() {
        return taskForm;
    }

    public void setTaskForm(Integer taskForm) {
        this.taskForm = taskForm;
        if(taskForm != null){
            this.taskFormDes = TaskFormEnum.getDesc(taskForm);
        }
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
        if(taskType != null){
            this.taskTypeDes = TaskTypeEnum.getDesc(taskType);
        }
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

//    public Integer getInviteEnergy() {
//        return inviteEnergy;
//    }
//
//    public void setInviteEnergy(Integer inviteEnergy) {
//        this.inviteEnergy = inviteEnergy;
//    }
//
//    public Integer getInviteLimit() {
//        return inviteLimit;
//    }
//
//    public void setInviteLimit(Integer inviteLimit) {
//        this.inviteLimit = inviteLimit;
//    }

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

    public Integer getTaskStatus() {
        return taskStatus;
    }

    public void setTaskStatus(Integer taskStatus) {
        this.taskStatus = taskStatus;
        if(taskStatus != null){
            this.taskStatusDes = TaskStatusEnum.getDesc(taskStatus);
        }else{
            this.taskStatus = 2;
            this.taskStatusDes = "禁用";
        }
    }

    public String getTaskStatusDes() {
        return taskStatusDes;
    }

    public void setTaskStatusDes(String taskStatusDes) {
        this.taskStatusDes = taskStatusDes;
    }

    public String getTaskClassificationDes() {
        return taskClassificationDes;
    }

    public void setTaskClassificationDes(String taskClassificationDes) {
        this.taskClassificationDes = taskClassificationDes;
    }

    public String getTaskFormDes() {
        return taskFormDes;
    }

    public void setTaskFormDes(String taskFormDes) {
        this.taskFormDes = taskFormDes;
    }

    public String getTaskTypeDes() {
        return taskTypeDes;
    }

    public void setTaskTypeDes(String taskTypeDes) {
        this.taskTypeDes = taskTypeDes;
    }

    public Double getShopAmountRatios() {
        return shopAmountRatios;
    }

    public void setShopAmountRatios(Double shopAmountRatios) {
        this.shopAmountRatios = shopAmountRatios;
    }

    public Integer getShopEnergyLimit() {
        return shopEnergyLimit;
    }

    public void setShopEnergyLimit(Integer shopEnergyLimit) {
        this.shopEnergyLimit = shopEnergyLimit;
    }

}
