package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * 绿能清零记录表
 * 用于存储指定周期内获得但未在规定时间前消耗完的绿能清零通知数据
 * 支持多年度重复使用，通过clearYear和clearCycle字段区分不同周期
 *
 * 索引建议（基于实际查询/原子占位模式，字段为 MongoDB 存储名）：
 * - {MallID:1, UserId:1, ClearYear:1, IsDel:1} - getByUserAndYear 幂等写入查询（可加唯一约束防重复）
 * - {MallID:1, ClearYear:1, Status:1, IsDel:1} - pagePendingRecords 待清零分页遍历
 * - {MallID:1, ClearYear:1, LastRemindSentDate:1} - claimNextRemindRecord 每秒 findAndModify 原子抢占提醒记录（高频，务必命中索引）
 * - {MallID:1, ClearYear:1, ClearedNoticeSentTime:1} - claimNextClearedNoticeRecord 每秒 findAndModify 原子抢占清零通知记录（高频，务必命中索引）
 * 说明：
 * - 后两个 claim 索引已精简为 3 字段：MallID+ClearYear 等值定位到单商场单年度批次，第三字段支撑 ne(today)/is(null) 筛选；
 *   Status(低区分度，与占位字段强相关) 与 IsDel(几乎全 false) 移出索引，作为回表后的过滤条件，避免五字段长索引徒增体积与写入维护成本。
 * - 每秒 TSP 触发的推送任务对 claim 查询高频调用，缺索引将导致全表扫描 + 锁竞争，是性能关键索引。
 * - 上述索引由 DBA 手动创建。
 */
@Document(collection = "HJPreClearEnergy")
public class HJPreClearEnergy extends BaseIDEntity {

    /**
     * 清零年度（必填）
     * 用于区分不同年度的清零，如2024、2025、2026等
     * 业务含义：标识本次清零操作所属的年度周期
     */
    @Field(value = "ClearYear")
    private Integer clearYear;

    /**
     * 绿能统计开始时间
     * 绿能获取统计的开始时间，如2024-01-01 00:00:00
     * 业务含义：定义本次清零统计的绿能获取时间范围起点
     */
    @Field(value = "EnergyStartDate")
    private String energyStartDate;

    /**
     * 绿能统计结束时间
     * 绿能获取统计的结束时间，如2025-01-01（统计截止到该日 00:00:00，含）
     * 业务含义：定义本次清零统计的绿能获取时间范围终点
     */
    @Field(value = "EnergyEndDate")
    private String energyEndDate;

    /**
     * 消费统计结束时间
     * 绿能消费统计的结束时间，如2026-01-01（统计截止到该日 00:00:00，含）
     * 业务含义：定义绿能消费的截止时间，超过此时间未消费的绿能将被清零
     */
    @Field(value = "ConsumeEndDate")
    private String consumeEndDate;

    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 手机号
     * 用于短信通知
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 指定周期内累计获取绿能值
     * 在energyStartDate至energyEndDate期间累计获得的绿能值
     */
    @Field(value = "TotalIncome")
    private Long totalIncomeEnergy;

    /**
     * 指定时间前累计消费绿能值
     * 在consumeEndDate之前累计消费的绿能值
     */
    @Field(value = "TotalExpense")
    private Long totalExpenseEnergy;

    /**
     * 预计清零绿能值
     * 计算公式：totalGainedEnergy - totalConsumedEnergy
     * 表示将要被清零的绿能数量
     */
    @Field(value = "PreClearEnergyValue")
    private Long preClearEnergyValue;


    /**
     * 实际清零绿能值
     * 计算公式：totalGainedEnergy - totalConsumedEnergy
     * 表示将要被清零的绿能数量
     */
    @Field(value = "ClearEnergyValue")
    private Long clearEnergyValue;

    /**
     * 处理状态
     * 0-无需处理
     * 1-待清零(PENDING)
     * 2-已清零(CLEARED)
     * 3-清零失败(FAILED)
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * 清零执行时间
     * 实际执行清零操作的时间
     */
    @Field(value = "ClearTime")
    private LocalDateTime clearTime;

    /**
     * 清零前提醒消息最近一次推送日期
     * 计算与推送解耦：提醒计算任务(深夜)仅落台账不发消息；提醒推送任务(到提醒时间点)据此按天幂等。
     * 清零前可配置多次提醒(如提前7天/3天/1天)，同一天最多命中一个提醒项，故按天去重：
     * 当此字段不等于当天日期时才推送，推送后写入当天日期——同一天重复触发不重发，不同提醒日各推一次。
     */
    @Field(value = "LastRemindSentDate")
    private LocalDate lastRemindSentDate;

    /**
     * 清零后通知消息已推送时间
     * 计算与推送解耦：清零计算任务(深夜)仅扣减/写明细不发通知，此字段为空表示清零后通知尚未推送；
     * 清零推送任务(到通知时间点)据此判断是否已推送，推送后写入时间实现幂等。
     */
    @Field(value = "ClearedNoticeSentTime")
    private LocalDateTime clearedNoticeSentTime;

    /**
     * 备注信息
     * 记录处理过程中的备注信息、异常情况等
     * 清零失败 原因描述
     */
    @Field(value = "Remark")
    private String remark;

    /**
     * 批次号
     * 用于标识同一批次处理的数据
     */
    @Field(value = "BatchNo")
    private String batchNo;

    /**
     * 操作人ID
     * 执行操作的管理员ID
     */
    @Field(value = "OperatorId")
    private Long operatorId;

    /**
     * 操作人姓名
     * 执行操作的管理员姓名
     */
    @Field(value = "OperatorName")
    private String operatorName;

    // Getter and Setter methods


    public Integer getClearYear() {
        return clearYear;
    }

    public void setClearYear(Integer clearYear) {
        this.clearYear = clearYear;
    }

    public String getEnergyStartDate() {
        return energyStartDate;
    }

    public void setEnergyStartDate(String energyStartDate) {
        this.energyStartDate = energyStartDate;
    }

    public String getEnergyEndDate() {
        return energyEndDate;
    }

    public void setEnergyEndDate(String energyEndDate) {
        this.energyEndDate = energyEndDate;
    }

    public String getConsumeEndDate() {
        return consumeEndDate;
    }

    public void setConsumeEndDate(String consumeEndDate) {
        this.consumeEndDate = consumeEndDate;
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

    public Long getTotalIncomeEnergy() {
        return totalIncomeEnergy;
    }

    public void setTotalIncomeEnergy(Long totalIncomeEnergy) {
        this.totalIncomeEnergy = totalIncomeEnergy;
    }

    public Long getTotalExpenseEnergy() {
        return totalExpenseEnergy;
    }

    public void setTotalExpenseEnergy(Long totalExpenseEnergy) {
        this.totalExpenseEnergy = totalExpenseEnergy;
    }

    public Long getPreClearEnergyValue() {
        return preClearEnergyValue;
    }

    public void setPreClearEnergyValue(Long preClearEnergyValue) {
        this.preClearEnergyValue = preClearEnergyValue;
    }

    public Long getClearEnergyValue() {
        return clearEnergyValue;
    }

    public void setClearEnergyValue(Long clearEnergyValue) {
        this.clearEnergyValue = clearEnergyValue;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }

    public LocalDate getLastRemindSentDate() {
        return lastRemindSentDate;
    }

    public void setLastRemindSentDate(LocalDate lastRemindSentDate) {
        this.lastRemindSentDate = lastRemindSentDate;
    }

    public LocalDateTime getClearedNoticeSentTime() {
        return clearedNoticeSentTime;
    }

    public void setClearedNoticeSentTime(LocalDateTime clearedNoticeSentTime) {
        this.clearedNoticeSentTime = clearedNoticeSentTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getBatchNo() {
        return batchNo;
    }

    public void setBatchNo(String batchNo) {
        this.batchNo = batchNo;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }
}
