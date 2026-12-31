package com.jd.mallcoo.custom.pojo.mongo.custom.shjl;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/2/21
 * @description：商户激励任务配置实体类
 */
@Document(collection = "SHJLTaskConfig")
public class SHJLTaskConfig extends BaseMallIdEntity {

    /**
     * 任务名称类型
      */
    @Field(value = "TaskNameType")
    private Integer taskNameType;

    /**
     * 任务名称
     */
    @Field(value = "TaskName")
    private String taskName;

    /**
     * 任务基本信息 json字符串  包括任务名称、奖励条件类型、奖励条件名称、任务单价、任务额度等
     * 根据任务名称类型 此字段信息不同
     */
    @Field(value = "TaskBaseInfo")
    private String taskBaseInfo;

    /**
     * 任务周期开始时间
     */
    @Field(value = "TaskStartTime")
    private LocalDateTime taskStartTime;

    /**
     * 任务周期结束时间
     */
    @Field(value = "TaskEndTime")
    private LocalDateTime taskEndTime;

    /**
     * 任务审核周期 每月几号
     */
    @Field(value = "ExamineMonthDay")
    private Integer examineMonthDay;

    /**
     * 参与商家
     */
    @Field(value = "StoreIds")
    private List<Long> storeIds;

    /**
     * 推广话术设置
     */
    @Field(value = "SpreadSpeech")
    private String spreadSpeech;

    /**
     * 任务步骤说明
     */
    @Field(value = "TaskStep")
    private String taskStep;

    /**
     * 推广海报底图
     */
    @Field(value = "PosterUrl")
    private String posterUrl;

    /**
     * 任务启用状态
     */
    @Field(value = "TaskEnableStatus")
    private Integer taskEnableStatus;

    /**
     * 任务完成数量
     */
    @Field(value = "CompletedNum")
    private  Long completedNum;

    public Long getCompletedNum() {
        return completedNum;
    }

    public void setCompletedNum(Long completedNum) {
        this.completedNum = completedNum;
    }

    public Integer getTaskEnableStatus() {
        return taskEnableStatus;
    }

    public void setTaskEnableStatus(Integer taskEnableStatus) {
        this.taskEnableStatus = taskEnableStatus;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Integer getTaskNameType() {
        return taskNameType;
    }

    public void setTaskNameType(Integer taskNameType) {
        this.taskNameType = taskNameType;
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
}
