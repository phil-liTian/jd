package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 绿能任务配置
 */
@Document(collection = "HJTaskConfig")
public class HJTaskConfig extends BaseMallIdEntity {

    /**
     * 任务编号
     */
    @Field(value = "TaskNo")
    private String taskNo;

    /**
     * 任务分类
     * TaskClassificationEnum
     */
    @Field(value = "TaskClassification")
    private Integer taskClassification;

    /**
     * 任务名称
     */
    @Field(value = "TaskName")
    private String taskName;

    /**
     * 任务图标
     */
    @Field(value = "TaskIcon")
    private String taskIcon;
    /**
     * 任务标题
     */
    @Field(value = "TaskTitle")
    private String taskTitle;
    /**
     * 任务副标题
     */
    @Field(value = "TaskSubTitle")
    private String taskSubTitle;
    /**
     * 规则标题
     */
    @Field(value = "RuleTitle")
    private String ruleTitle;
    /**
     * 规则描述
     */
    @Field(value = "RuleDes")
    private String ruleDes;
    /**
     * 任务形式
     * TaskFormEnum
     */
    @Field(value = "taskForm")
    private Integer taskForm;
    /**
     * 任务类型
     * TaskTypeEnum
     */
    @Field(value = "TaskType")
    private Integer taskType;

    //region 分享配置
    /**
     * 是否开启分享
     */
    @Field(value = "HasShare")
    private Boolean hasShare;
    @Field(value = "ShareImage")
    private String shareImage;
    @Field(value = "ShareTitle")
    private String shareTitle;
    @Field(value = "ShareContent")
    private String shareContent;
    //endregion

    //region 邀请奖励
//    /**
//     * 邀请人奖励能量
//     */
//    @Field(value = "InviteEnergy")
//    private Integer inviteEnergy;
//    /**
//     * 邀请人限制奖励次数
//     */
//    @Field(value = "InviteLimit")
//    private Integer inviteLimit;
    /**
     * 被邀人奖励能量
     */
    @Field(value = "BeInviteEnergy")
    private Integer beInviteEnergy;
    /**
     * 被邀人限制奖励次数
     */
    @Field(value = "BeInviteLimit")
    private Integer beInviteLimit;
    //endregion

    /**
     * 是否开启场内定位验证
     */
    @Field(value = "HasGPS")
    private Boolean hasGPS;

    //region 任务描述 【步行、绑车牌、 缴费、拍照上传、绿色消费、签到】
    /**
     * 任务描述
     */
    @Field(value = "TaskDes")
    private String taskDes;

    /**
     * 任务条件
     * eg: 多少步
     */
    @Field(value = "TaskConditions")
    private Integer taskConditions;

    /**
     * 任务能量 ==邀请人奖励能量
     *
     * 消费任务
     * 单人 每日 绿能 限额
     */
    @Field(value = "TaskEnergy")
    private Integer taskEnergy;

    /**
     * 任务限额 ==邀请人限制奖励次数
     *
     * 消费任务
     * 单人 每日 次数 限额
     */
    @Field(value = "TaskLimit")
    private Integer taskLimit;

    //endregion end任务描述


    //region 任务列表提示文案、提示文案、按钮文案、参考照片、背景照片【拍照上传 + 绿色消费】
    /**
     * 任务列表提示文案
     */
    @Field(value = "ListPromptText")
    private String listPromptText;
    /**
     * 拍照区/扫码区 文案
     */
    @Field(value = "PhotoPromptText")
    private String photoPromptText;
    /**
     * 按钮文案
     */
    @Field(value = "ButtonPromptText")
    private String buttonPromptText;
    /**
     * 参考照片
     */
    @Field(value = "ReferencePhoto")
    private String referencePhoto;


    /**
     * 参考照片
     */
    @Field(value = "ReferencePhotoList")
    private List<String> referencePhotoList;


    /**
     * 背景照片 / 参考照片
     */
    @Field(value = "ReferenceBackground")
    private String referenceBackground;
    //endregion end拍照上传 + 绿色消费


    //region 绿色消费
    /**
     * 不可积分商户 消费金额兑换能量值的比例
     */
    @Field(value = "AmountRatios")
    private Double amountRatios;
    /**
     * 不可积分商户 能量值限额
     * 单次最多可获得多少能量值
     */
    @Field(value = "EnergyLimit")
    private Integer energyLimit;

    /**
     * 积分商户 消费金额兑换能量值的比例
     */
    @Field(value = "ShopAmountRatios")
    private Double shopAmountRatios;
    /**
     * 积分商户 能量值限额
     * 单次最多可获得多少能量值
     */
    @Field(value = "ShopEnergyLimit")
    private Integer shopEnergyLimit;


    /**
     * 门店每日任务上限次数
     * 消费任务 可配置
     * 单人单店每日限额
     */
    @Field(value = "ShopLimit")
    private Integer shopLimit;

    //endregion end绿色消费


    //region 签到
    /**
     * 连续签到天数
     */
    @Field(value = "ContinuousSignIn")
    private Integer continuousSignIn;

    /**
     * 连续签到额外能量
     */
    @Field(value = "ExtraEnergy")
    private Integer extraEnergy;
    //endregion end签到


    //region 打卡点
    /**
     * 打卡点列表
     */
    @Field(value = "CheckInPointList")
    private List<CheckInPointModel> checkInPointList;
    //endregion da ka dian


    //region 阅读
    /**
     * 阅读管理页面
     */
    @Field(value = "PageInfoList")
    private List<ExternalTaskInfoModel> pageInfoList;
    //endregion yue du

    //region 活动
    @Field(value = "ActivityInfoList")
    private List<ExternalTaskInfoModel> activityInfoList;
    //endregion huo dong

    /**
     * 任务状态
     * TaskStatusEnum
     */
    @Field(value = "TaskStatus")
    private Integer taskStatus;

    /**
     * 权重
     */
    @Field(value = "Rank")
    private Integer rank;

    /**
     * 每人每周任务次数上限
     */
    @Field(value = "WeekLimit")
    private Integer weekLimit;

    /**
     * 打开 链接
     */
    @Field(value = "Url")
    private String url;

    @Field(value = "SysID")
    private String sysID;

    /**
     * 组件描述
     */
    @Field(value = "SysDesc")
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
    }

    public String getTaskNo() {
        return taskNo;
    }

    public void setTaskNo(String taskNo) {
        this.taskNo = taskNo;
    }

    public Integer getTaskStatus() {
        return taskStatus;
    }

    public void setTaskStatus(Integer taskStatus) {
        this.taskStatus = taskStatus;
    }

    public Integer getTaskClassification() {
        return taskClassification;
    }

    public void setTaskClassification(Integer taskClassification) {
        this.taskClassification = taskClassification;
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
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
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

    public List<CheckInPointModel> getCheckInPointList() {
        return checkInPointList;
    }

    public void setCheckInPointList(List<CheckInPointModel> checkInPointList) {
        this.checkInPointList = checkInPointList;
    }

    public List<ExternalTaskInfoModel> getPageInfoList() {
        return pageInfoList;
    }

    public void setPageInfoList(List<ExternalTaskInfoModel> pageInfoList) {
        this.pageInfoList = pageInfoList;
    }

    public List<ExternalTaskInfoModel> getActivityInfoList() {
        return activityInfoList;
    }

    public void setActivityInfoList(List<ExternalTaskInfoModel> activityInfoList) {
        this.activityInfoList = activityInfoList;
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

    public Integer getWeekLimit() {
        return weekLimit;
    }

    public void setWeekLimit(Integer weekLimit) {
        this.weekLimit = weekLimit;
    }
}
