package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;
import java.time.LocalDateTime;

@Document(collection = "GreenValueRecord")
@AutoRepository
public class GreenValueRecord extends BusinessLongEntity {
    //region 用户信息
    @Field("UserId")
    private Long userId;
    @Field("UserName")
    private String userName;
    @Field("Mobile")
    private String mobile;
    @Field("CardNo")
    private String cardNo;
    /**
     * 卡等级id
     */
    @Field("CardTypeID")
    private Integer cardTypeID;
    /**
     * 会员卡等级0~20
     */
    @Field("CardLevel")
    private Integer cardLevel;
    /**
     * 当前会员卡名称（等级）
     */
    @Field("CardTitle")
    private String cardTitle;

    @Field("UserCurrGreenValue")
    private Long userCurrGreenValue;
    //endregion

    //region 绿意值

    /**
     * 记录产生时间
     */
    @Field("RecordTime")
    private LocalDateTime recordTime;
    @Field("ExpireTime")
    private LocalDateTime expireTime;
    /**
     * 变化值
     */
    @Field("Value")
    private Integer value;
    /**
     * 领取状态
     * 0:待领取
     * 1：已领取
     * 2:已过期
     * 3:已作废
     */
    @Field("Status")
    private Integer status;
    /**
     * 领取时间
     */
    @Field("CollectionTime")
    private LocalDateTime collectionTime;
    //endregion

    //region 任务信息
    @Field("TaskId")
    private Long taskId;

    /**
     * 任务名称
     */
    @Field("TaskName")
    private String taskName;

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
    @Field("TaskType")
    private Integer taskType;
    /**
     *认证任务完成详情
     */
    @Field("OfficeSpaceReward")
    private OfficeSpaceTask.OfficeSpaceReward officeSpaceReward;
    /**
     * 助力分享任务完成详情
     */
    @Field("ShareTaskReward")
    private ShareTask.ShareTaskReward shareTaskReward;
    /**
     * 绿色步数任务完成详情
     */
    @Field("StepTaskReward")
    private StepTask.StepTaskReward stepTaskReward;
    /**
     * 绿色消费任务完成详情
     */
    @Field("ConsumerTaskReward")
    private ConsumerTask.ConsumerTaskReward consumerTaskReward;
    /**
     * 打卡任务完成详情
     */
    @Field("ClockTaskReward")
    private ClockTask.ClockTaskReward clockTaskReward;
    /**
     * 报名活动任务完成详情
     */
    @Field("ActivityTaskReward")
    private ActivityTask.ActivityTaskReward activityTaskReward;


    //endregion

    //region 绿意值消耗信息
    @Field("BounsExpendableGreenValue")
    private ExpendableGreenValue.BounsExpendableGreenValue bounsExpendableGreenValue;
    @Field("GiftExpendableGreenValue")
    private ExpendableGreenValue.GiftExpendableGreenValue giftExpendableGreenValue;
    @Field("ReturnExpendableGreenValue")
    private ExpendableGreenValue.ReturnExpendableGreenValue returnExpendableGreenValue;

    //endregion


    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public Long getUserCurrGreenValue() {
        return userCurrGreenValue;
    }

    public void setUserCurrGreenValue(Long userCurrGreenValue) {
        this.userCurrGreenValue = userCurrGreenValue;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public LocalDateTime getCollectionTime() {
        return collectionTime;
    }

    public void setCollectionTime(LocalDateTime collectionTime) {
        this.collectionTime = collectionTime;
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
        this.recordTime = recordTime;
    }

    public Integer getValue() {
        if(value==null){
            value=0;
        }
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
