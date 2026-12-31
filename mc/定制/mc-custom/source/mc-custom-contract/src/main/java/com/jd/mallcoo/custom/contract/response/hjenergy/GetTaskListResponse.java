package com.jd.mallcoo.custom.contract.response.hjenergy;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.CheckInPointModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.ExternalTaskInfoModel;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

public class GetTaskListResponse {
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

    @ApiModelProperty(value = "是否已获得、是否已完成任务、是否已达限额")
    private Boolean received;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间")
    private LocalDateTime createTime;

    //region 打卡点
    /**
     * 打卡点列表
     */
    @ApiModelProperty(value = "打卡点列表")
    private List<CheckInPointModelDto> checkInPointList;
    //endregion da ka dian


    //region 阅读
    /**
     * 阅读管理页面
     */
    @ApiModelProperty(value = "阅读管理页面")
    private List<ExternalTaskInfoModelDto> pageInfoList;
    //endregion yue du

    //region 活动
    @ApiModelProperty(value = "活动")
    private List<ExternalTaskInfoModelDto> activityInfoList;
    //endregion huo dong

    @ApiModelProperty(value = "每人每周能量值上限")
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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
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

    public Boolean getReceived() {
        return received;
    }

    public void setReceived(Boolean received) {
        this.received = received;
    }
}
