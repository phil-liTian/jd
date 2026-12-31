package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 碳明细
 */
@Document(value = "HJCarbonDetail")
public class HJCarbonDetail extends BaseIDEntity {

    /**
     * 碳明细ID
     * 碳明细表唯一值
     */
    @Field(value = "CarbonNo")
    private String carbonNo;

    /**
     * 绿豆芽唯一单号
     */
    @Field(value = "RefOrderID")
    private String refOrderID;

    /**
     * 任务ID
     * 绿能任务配置唯一值【HJTaskConfig.TaskNo】
     */
    @Field(value = "TaskNo")
    private String taskNo;

    /**
     * 任务名称
     * 当使用绿色能量换取碳值时，以发生动作记录为任务名称即记为“兑换树苗”
     */
    @Field(value = "TaskName")
    private String taskName;


    /**
     * 任务图标
     */
    @Field(value = "TaskIcon")
    private String taskIcon;


    /**
     * 任务明细ID
     * 任务进度记录表唯一值【HJTaskProgress.RecordNo】
     */
    @Field(value = "TaskRecordNo")
    private String taskRecordNo;

    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 任务形式
     * TaskFormEnum
     * 步行
     * 自带杯
     * 当使用绿色能量换取碳值时， 任务形式记为兑换
     */
    @Field(value = "taskForm")
    private Integer taskForm;

    /**
     * 达成值
     */
    @Field(value = "AchievementValue")
    private Integer achievementValue;

    /**
     * 碳值
     * 单位 kg 克
     */
    @Field(value = "CarbonValue")
    private Double carbonValue;

    /**
     * 发放状态
     * CarbonDetailStatusEnum
     */
    @Field(value = "GrantStatus")
    private Integer grantStatus;

    /**
     * 数据来源
     * EnergyDataSourceEnum
     */
    @Field(value = "DataSource")
    private Integer dataSource;

    /**
     * 兑换时间
     */
    @Field(value = "ExchangeTime")
    private LocalDateTime exchangeTime;

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }


    public String getTaskIcon() {
        return taskIcon;
    }

    public void setTaskIcon(String taskIcon) {
        this.taskIcon = taskIcon;
    }

    public String getCarbonNo() {
        return carbonNo;
    }

    public void setCarbonNo(String carbonNo) {
        this.carbonNo = carbonNo;
    }

    public String getTaskNo() {
        return taskNo;
    }

    public void setTaskNo(String taskNo) {
        this.taskNo = taskNo;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public String getTaskRecordNo() {
        return taskRecordNo;
    }

    public void setTaskRecordNo(String taskRecordNo) {
        this.taskRecordNo = taskRecordNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getTaskForm() {
        return taskForm;
    }

    public void setTaskForm(Integer taskForm) {
        this.taskForm = taskForm;
    }

    public Integer getAchievementValue() {
        return achievementValue;
    }

    public void setAchievementValue(Integer achievementValue) {
        this.achievementValue = achievementValue;
    }

    public Integer getGrantStatus() {
        return grantStatus;
    }

    public void setGrantStatus(Integer grantStatus) {
        this.grantStatus = grantStatus;
    }

    public String getRefOrderID() {
        return refOrderID;
    }

    public void setRefOrderID(String refOrderID) {
        this.refOrderID = refOrderID;
    }

    public Double getCarbonValue() {
        return carbonValue;
    }

    public void setCarbonValue(Double carbonValue) {
        this.carbonValue = carbonValue;
    }

}
