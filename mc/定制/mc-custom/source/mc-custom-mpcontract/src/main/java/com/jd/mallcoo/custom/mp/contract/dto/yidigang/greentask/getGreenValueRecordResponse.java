package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonIgnore;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;

public class getGreenValueRecordResponse extends BaseDto {
    //region 用户信息
    @ExcelProperty("用户id")
    private Long userId;
    @ExcelProperty("用户名")
    private String userName;
    @ExcelProperty("手机号")
    private String mobile;
    @ExcelProperty("会员卡号")
    private String cardNo;
    /**
     * 卡等级id
     */
    @ExcelIgnore
    private Integer cardTypeID;
    /**
     * 会员卡等级0~20
     */
    @ExcelIgnore
    private Integer cardLevel;
    /**
     * 当前会员卡名称（等级）
     */
    @ExcelProperty("卡等级")
    private String cardTitle;
    //endregion

    //region 绿意值

    /**
     * 记录产生时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime recordTime;
    @ExcelProperty("触发时间")
    private String txtRecordTime;
    /**
     * 变化值
     */
    @ExcelProperty("绿意值")
    private Integer value;
    /**
     * 领取状态
     * 0:待领取
     * 1：已领取
     * 2:已过期
     * 3:已作废
     */
    @ExcelIgnore
    private Integer status;
    /**
     * 领取时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime collectionTime;
    @ExcelProperty("领取时间")
    private String txtCollectionTime;
    //endregion

    //region 任务信息
    @ExcelProperty("任务id")
    private Long taskId;

    /**
     * 任务名称
     */
    @ExcelProperty("任务名称")
    private String taskName;
    @ExcelProperty("详细描述")
    private String description;

    /**
     * 1:写字楼认证
     * 2:助力分享
     * 3:绿色步数
     * 4:绿色消费
     * 5:打卡任务
     * 6:报名活动
     *
     * 7:兑换礼品回滚
     * -1:兑换积分扣除
     * -2：兑换礼品扣除
     * -3：退货退积分扣除
     * -4：退活动订单扣除
     */
    @ExcelIgnore
    private Integer taskType;

    @ExcelProperty("绿意值类型")
    private String txtTaskType;
    /**
     *认证任务完成详情
     */
    @JsonIgnore
    @ExcelIgnore
    private OfficeSpaceTask.OfficeSpaceReward officeSpaceReward;
    /**
     * 助力分享任务完成详情
     */

    @JsonIgnore
    @ExcelIgnore
    private ShareTask.ShareTaskReward shareTaskReward;
    /**
     * 绿色步数任务完成详情
     */
    @JsonIgnore
    @ExcelIgnore
    private StepTask.StepTaskReward stepTaskReward;
    /**
     * 绿色消费任务完成详情
     */
    @JsonIgnore
    @ExcelIgnore
    private ConsumerTask.ConsumerTaskReward consumerTaskReward;
    /**
     * 打卡任务完成详情
     */
    @JsonIgnore
    @ExcelIgnore
    private ClockTask.ClockTaskReward clockTaskReward;
    /**
     * 报名活动任务完成详情
     */
    @JsonIgnore
    @ExcelIgnore
    private ActivityTask.ActivityTaskReward activityTaskReward;

    //endregion

    //region 绿意值消耗信息
    @JsonIgnore
    @ExcelIgnore
    private ExpendableGreenValue.BounsExpendableGreenValue bounsExpendableGreenValue;
    @JsonIgnore
    @ExcelIgnore
    private ExpendableGreenValue.GiftExpendableGreenValue giftExpendableGreenValue;
    @JsonIgnore
    @ExcelIgnore
    private ExpendableGreenValue.ReturnExpendableGreenValue returnExpendableGreenValue;
    //endregion


    public String getTxtRecordTime() {
        return txtRecordTime;
    }

    public String getTxtCollectionTime() {
        return txtCollectionTime;
    }

    public String getTxtTaskType() {
        return txtTaskType;
    }

    public IGreenDetail getGreenDetail() {
        IGreenDetail result = null;
        switch (taskType) {
            case 1:
                txtTaskType = "写字楼认证";
                result = officeSpaceReward;
                break;
            case 2:
                txtTaskType = "助力分享";
                result = shareTaskReward;
                break;
            case 3:
                txtTaskType = "绿色步数";
                result = stepTaskReward;
                break;
            case 4:
                txtTaskType = "绿色消费";
                result = consumerTaskReward;
                break;
            case 5:
                txtTaskType = "打卡任务";
                result = clockTaskReward;
                break;
            case 6:
                txtTaskType = "报名活动";
                result = activityTaskReward;
                break;
            case -1:
                txtTaskType = "兑换积分扣除";
                result = bounsExpendableGreenValue;
                break;
            case -2:
            case 7:
                txtTaskType = "兑换礼品回滚";//兑换礼品扣除
                result = giftExpendableGreenValue;
                break;
            case -3:
            case -4:
                txtTaskType = "退货退积分扣除";//退活动订单扣除
                result = returnExpendableGreenValue;
                break;
        }
        if (taskType == -2) {
            txtTaskType = "兑换礼品扣除";
        }
        if (taskType == -4) {
            txtTaskType = "退活动订单扣除";
        }
        if (result != null) {
            setDescription(result.Description());
        }
        return result;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public LocalDateTime getRecordTime() {
        return recordTime;
    }

    public void setRecordTime(LocalDateTime recordTime) {
        if (recordTime != null) {
            txtRecordTime = DateTimeUtil.getLocalDateTimeToStr(recordTime, null);
        }
        this.recordTime = recordTime;
    }

    public Integer getValue() {
        return value;
    }

    public void setValue(Integer value) {
        this.value = value;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getCollectionTime() {
        return collectionTime;
    }

    public void setCollectionTime(LocalDateTime collectionTime) {
        if (collectionTime != null) {
            txtCollectionTime = DateTimeUtil.getLocalDateTimeToStr(collectionTime, null);
        }
        this.collectionTime = collectionTime;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public String getDescription() {
        getGreenDetail();
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public OfficeSpaceTask.OfficeSpaceReward getOfficeSpaceReward() {
        return officeSpaceReward;
    }

    public void setOfficeSpaceReward(OfficeSpaceTask.OfficeSpaceReward officeSpaceReward) {
        this.officeSpaceReward = officeSpaceReward;
    }

    public ShareTask.ShareTaskReward getShareTaskReward() {
        return shareTaskReward;
    }

    public void setShareTaskReward(ShareTask.ShareTaskReward shareTaskReward) {
        this.shareTaskReward = shareTaskReward;
    }

    public StepTask.StepTaskReward getStepTaskReward() {
        return stepTaskReward;
    }

    public void setStepTaskReward(StepTask.StepTaskReward stepTaskReward) {
        this.stepTaskReward = stepTaskReward;
    }

    public ConsumerTask.ConsumerTaskReward getConsumerTaskReward() {
        return consumerTaskReward;
    }

    public void setConsumerTaskReward(ConsumerTask.ConsumerTaskReward consumerTaskReward) {
        this.consumerTaskReward = consumerTaskReward;
    }

    public ClockTask.ClockTaskReward getClockTaskReward() {
        return clockTaskReward;
    }

    public void setClockTaskReward(ClockTask.ClockTaskReward clockTaskReward) {
        this.clockTaskReward = clockTaskReward;
    }

    public ActivityTask.ActivityTaskReward getActivityTaskReward() {
        return activityTaskReward;
    }

    public void setActivityTaskReward(ActivityTask.ActivityTaskReward activityTaskReward) {
        this.activityTaskReward = activityTaskReward;
    }

    public ExpendableGreenValue.BounsExpendableGreenValue getBounsExpendableGreenValue() {
        return bounsExpendableGreenValue;
    }

    public void setBounsExpendableGreenValue(ExpendableGreenValue.BounsExpendableGreenValue bounsExpendableGreenValue) {
        this.bounsExpendableGreenValue = bounsExpendableGreenValue;
    }

    public ExpendableGreenValue.GiftExpendableGreenValue getGiftExpendableGreenValue() {
        return giftExpendableGreenValue;
    }

    public void setGiftExpendableGreenValue(ExpendableGreenValue.GiftExpendableGreenValue giftExpendableGreenValue) {
        this.giftExpendableGreenValue = giftExpendableGreenValue;
    }

    public ExpendableGreenValue.ReturnExpendableGreenValue getReturnExpendableGreenValue() {
        return returnExpendableGreenValue;
    }

    public void setReturnExpendableGreenValue(ExpendableGreenValue.ReturnExpendableGreenValue returnExpendableGreenValue) {
        this.returnExpendableGreenValue = returnExpendableGreenValue;
    }
}
