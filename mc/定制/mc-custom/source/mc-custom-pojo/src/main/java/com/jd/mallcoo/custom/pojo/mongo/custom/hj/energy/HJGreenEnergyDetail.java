package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 绿能明细
 * <p>
 * 【索引要求-需 DBA 手工创建】绿能清零执行链路依赖唯一索引作为幂等锁：
 * <pre>
 * db.HJGreenEnergyDetail.createIndex(
 *     {MallID: 1, UserId: 1, TaskNo: 1, TaskClassification: 1},
 *     {unique: true, name: "uk_mall_user_task_clear",
 *      partialFilterExpression: {TaskClassification: 101}}
 * )
 * </pre>
 * 说明：清零执行采用「先写 CLEAR 明细(抢占) → 再扣减余额 → 扣减失败则删除明细回滚」的写序，
 * 以维持不变式「有 CLEAR 明细 ⇔ 已真实扣减余额」。
 * 若该唯一索引缺失，多 Pod 并发或任务重跑时将无法阻止重复写入清零明细，会造成重复扣减。
 * 注意：仅对 TaskClassification=101(绿能清零) 建 partial 唯一索引，避免影响其他类型明细的正常多条写入。
 * <p>
 * 【索引要求-需 DBA 手工创建】清零收支统计(库端聚合求和)依赖如下索引，缺失将退化为全表扫描：
 * <pre>
 * db.HJGreenEnergyDetail.createIndex(
 *     {MallID: 1, UserId: 1, EnergyValue: 1, CreateTime: 1, IsDel: 1},
 *     {name: "ix_mall_user_value_time"}
 * )
 * </pre>
 * 说明：清零提醒/执行链路会在全商场范围逐用户统计「截止时刻前的收入合计与支出合计」，
 * 由 MongoDB 的 $match + $group + $sum 在库端完成(见 HJEnergyDetailRepository#sumEnergyValue)。
 * MallID+UserId 等值定位到单用户，EnergyValue 支撑 gt(0)/lt(0) 方向筛选，CreateTime 支撑 lte 上界范围，
 * 该索引缺失时每个用户的统计都会全表扫描，用户量大时会造成严重的数据库负载。
 */
@Document(collection = "HJGreenEnergyDetail")
public class HJGreenEnergyDetail extends BaseIDEntity {

    /**
     * 绿能明细ID
     * 绿能明细编号
     */
    @Field(value = "EnergyNo")
    private String energyNo;

    /**
     * 任务ID
     * 绿能任务配置唯一值【HJTaskConfig.TaskNo】
     * 9998 树苗奖励
     * 9999 历史绿能
     * 10000 第三方绿能增加
     *
     */
    @Field(value = "TaskNo")
    private String taskNo;

    /**
     * 任务名称
     * 当发生扣减时，以发生动作记录为任务名称
     * 兑换树苗、兑换积分、兑换碳、兑换礼品
     */
    @Field(value = "TaskName")
    private String taskName;

    /**
     * 任务图标
     */
    @Field(value = "TaskIcon")
    private String taskIcon;

    /**
     * 任务分类
     * TaskClassificationEnum
     * 当发生扣减时， 任务分类记为兑换
     */
    @Field(value = "TaskClassification")
    private Integer taskClassification;

    /**
     * 任务形式
     */
    @Field(value = "TaskForm")
    private Integer taskForm;

    /**
     * 兑换类型
     * ExchangeTypeEnum
     */
    @Field(value = "ExchangeType")
    private Integer exchangeType;

    /**
     * 任务明细ID
     * 任务进度记录表唯一值【HJTaskProgress.RecordNo】
     */
    @Field(value = "TaskRecordNo")
    private String taskRecordNo;

    /**
     * 任务完成时间
     */
    @Field(value = "TaskRecordTime")
    private LocalDateTime taskRecordTime;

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
     * 能量值
     * 正值为增加能量；负值为扣减能量
     */
    @Field(value = "EnergyValue")
    private Integer energyValue;

    /**
     * 外部单号
     * 兑换订单单号 【HJExchangeDetail . ExchangeNo】
     * 第三方增减绿能单号-唯一
     */
    @Field(value = "RefID")
    private String refID;

    /**
     * 记录创建者id
     */
    @Field("CreatorID")
    private Long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("Creator")
    private String creator;

    /**
     * 手动调整 原因
     * 美盛增减积分 - 备注
     */
    @Field(value = "Reason")
    private String reason;

    /**
     * 数据来源
     * EnergyDataSourceEnum
     */
    @Field(value = "DataSource")
    private Integer dataSource;

    /**
     * 能量 收集时间
     */
    @Field(value = "CollectTime")
    private LocalDateTime collectTime;

    public LocalDateTime getCollectTime() {
        return collectTime;
    }

    public void setCollectTime(LocalDateTime collectTime) {
        this.collectTime = collectTime;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public LocalDateTime getTaskRecordTime() {
        return taskRecordTime;
    }

    public void setTaskRecordTime(LocalDateTime taskRecordTime) {
        this.taskRecordTime = taskRecordTime;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public Long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(Long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public Integer getExchangeType() {
        return exchangeType;
    }

    public void setExchangeType(Integer exchangeType) {
        this.exchangeType = exchangeType;
    }

    public Integer getTaskForm() {
        return taskForm;
    }

    public void setTaskForm(Integer taskForm) {
        this.taskForm = taskForm;
    }

    public String getTaskIcon() {
        return taskIcon;
    }

    public void setTaskIcon(String taskIcon) {
        this.taskIcon = taskIcon;
    }

    public String getEnergyNo() {
        return energyNo;
    }

    public void setEnergyNo(String energyNo) {
        this.energyNo = energyNo;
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

    public Integer getTaskClassification() {
        return taskClassification;
    }

    public void setTaskClassification(Integer taskClassification) {
        this.taskClassification = taskClassification;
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

    public Integer getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(Integer energyValue) {
        this.energyValue = energyValue;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }
}
