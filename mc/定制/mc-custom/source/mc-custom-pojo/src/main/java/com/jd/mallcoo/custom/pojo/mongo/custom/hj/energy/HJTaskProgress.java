package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 任务进度记录表
 */
@Document(collection = "HJTaskProgress")
public class HJTaskProgress extends BaseIDEntity {

    /**
     * 任务明细ID
     * 任务进度记录表唯一值
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * 任务ID
     * 绿能任务配置唯一值【HJTaskConfig.TaskNo】
     */
    @Field(value = "TaskNo")
    private String taskNo;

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
     * 状态更新时间
     */
    @Field(value = "StatusUpdateTime")
    private LocalDateTime statusUpdateTime;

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
     * 任务分类
     * TaskClassificationEnum
     */
    @Field(value = "TaskClassification")
    private Integer taskClassification;

    /**
     * 任务形式
     */
    @Field(value = "TaskForm")
    private Integer taskForm;

    /**
     * 达成值
     * 邀请任务：邀请人的达成值为助力人UID，助力人的达成值为邀请人UID
     * 步行：达成任务时的步数
     * 绑定车牌/车辆缴费：达成任务时事件中的车牌
     * 计时阅读：达成任务时事件中的页面id
     * 参与活动：达成任务时事件中关联的活动id
     * 拍照上传/自带杯：照片
     * 扫码打卡：达成任务时的扫码点名称
     * 绿色消费：达成任务时的商户（拍照的以前端选择从哪个商户提交进行审核）
     * 签到：固定为签到
     * 循环使用：达成任务事件中的物品id（如无则固定为循环使用）
     */
    @Field(value = "AchievementValue")
    private String achievementValue;

    /**
     * 达成值 补充描述
     * 邀请任务：昵称
     * 步行：达成任务时的步数
     * 绑定车牌/车辆缴费：达成任务时事件中的车牌
     * 计时阅读：文章标题
     * 参与活动：活动标题
     * 拍照上传/自带杯：【图片地址】
     * 扫码打卡：【打卡点ID】
     * 绿色消费：商户ID
     * 签到：固定为签到
     * 循环使用：物品名称
     */
    @Field(value = "AchievementValueDes")
    private String achievementValueDes;

    @Field(value = "AchievementValueRemark")
    private String achievementValueRemark;

    /**
     * 邀请任务重，助力人头像
     */
    @Field(value = "Avatar")
    private String avatar;

    /**
     * 能量值
     */
    @Field(value = "EnergyValue")
    private Integer energyValue;

    /**
     * 碳值
     * 废弃
     */
    @Field(value = "CarbonValue")
    private Integer carbonValue;

    /**
     * 审核状态
     * TaskAuditStatusEnum
     */
    @Field(value = "AuditStatus")
    private Integer auditStatus;

    /**
     * 发放结果
     * TaskRewardResultEnum
     */
    @Field(value = "RewardResult")
    private Integer rewardResult;


    /**
     * 金额
     * 当任务分类为“绿色消费”时，金额必填
     */
    @Field(value = "ConsumptionAmount")
    private BigDecimal consumptionAmount;

    /**
     * 原因
     */
    @Field(value = "Reason")
    private String reason;

    /**
     * 审核人
     */
    @Field(value = "AuditorID")
    private long auditorID;
    /**
     * 审核人
     */
    @Field(value = "Auditor")
    private String auditor;

    /**
     * 审核时间
     */
    @Field(value = "AuditTime")
    private LocalDateTime auditTime;

    /**
     * 能量待领取 过期时间
     */
    @Field(value = "ExpirationTime")
    private LocalDateTime expirationTime;


    /**
     * 外部单号
     * 订阅消息触发任务达成-唯一
     */
    @Field(value = "RefID")
    private String refID;

    /**
     * 数据来源
     * EnergyDataSourceEnum
     */
    @Field(value = "DataSource")
    private Integer dataSource;

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public String getAchievementValueRemark() {
        return achievementValueRemark;
    }

    public void setAchievementValueRemark(String achievementValueRemark) {
        this.achievementValueRemark = achievementValueRemark;
    }

    public String getTaskIcon() {
        return taskIcon;
    }

    public void setTaskIcon(String taskIcon) {
        this.taskIcon = taskIcon;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public Integer getTaskClassification() {
        return taskClassification;
    }

    public void setTaskClassification(Integer taskClassification) {
        this.taskClassification = taskClassification;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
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

    public LocalDateTime getStatusUpdateTime() {
        return statusUpdateTime;
    }

    public void setStatusUpdateTime(LocalDateTime statusUpdateTime) {
        this.statusUpdateTime = statusUpdateTime;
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

    public String getAchievementValue() {
        return achievementValue;
    }

    public void setAchievementValue(String achievementValue) {
        this.achievementValue = achievementValue;
    }

    public Integer getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(Integer energyValue) {
        this.energyValue = energyValue;
    }

    public Integer getCarbonValue() {
        return carbonValue;
    }

    public void setCarbonValue(Integer carbonValue) {
        this.carbonValue = carbonValue;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public Integer getRewardResult() {
        return rewardResult;
    }

    public void setRewardResult(Integer rewardResult) {
        this.rewardResult = rewardResult;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public long getAuditorID() {
        return auditorID;
    }

    public void setAuditorID(long auditorID) {
        this.auditorID = auditorID;
    }

    public String getAuditor() {
        return auditor;
    }

    public void setAuditor(String auditor) {
        this.auditor = auditor;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public BigDecimal getConsumptionAmount() {
        return consumptionAmount;
    }

    public void setConsumptionAmount(BigDecimal consumptionAmount) {
        this.consumptionAmount = consumptionAmount;
    }

    public LocalDateTime getExpirationTime() {
        return expirationTime;
    }

    public void setExpirationTime(LocalDateTime expirationTime) {
        this.expirationTime = expirationTime;
    }

    public String getAchievementValueDes() {
        return achievementValueDes;
    }

    public void setAchievementValueDes(String achievementValueDes) {
        this.achievementValueDes = achievementValueDes;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }
}
