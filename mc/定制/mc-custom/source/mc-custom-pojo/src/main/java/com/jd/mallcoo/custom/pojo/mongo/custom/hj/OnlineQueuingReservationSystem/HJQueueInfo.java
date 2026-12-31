package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 荟聚 线上排队信息
 */
@Document(collection = "HJQueueInfo")
public class HJQueueInfo extends BaseIDEntity {

    /**
     * 编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * 活动ID
     */
    @Field(value = "ActivityID")
    private Long activityID;
    /**
     * 活动标题
     */
    @Field(value = "ActivityTitle")
    private String activityTitle;

    /**
     * 排号配置
     */
    @Field(value = "ConfigID")
    private Long configID;
    @Field(value = "ConfigNo")
    private String configNo;


    /**
     * 活动图标
     */
    @Field(value = "ActivityImage")
    private String activityImage;
    /**
     * 入场类型
     * 1: 排队入场
     * 2: 预约入场
     */
    @Field(value = "EntryMethodType")
    private Integer entryMethodType;

    /**
     * 排队号码
     */
    @Field(value = "SignNo")
    private String signNo;

    /**
     * 确认排队时间
     */
    @Field(value = "QueueTime")
    private LocalDateTime queueTime;

    /**
     * 参与人数
     */
    @Field(value = "Number")
    private Integer number;

    /**
     * 首次叫号时间
     */
    @Field(value = "CallTime")
    private LocalDateTime callTime;

    /**
     * 超时过号时效
     */
    @Field(value = "CallAheadTime")
    private int callAheadTime; // 提前叫号时间，即顾客被叫到号后的等待时间（分钟）

    /**
     * 排队状态
     * 0:无意义
     * 1: 已叫号
     * 2：排队中
     * 3：已过号
     * 4：已入场
     * 5：已取消
     * 6：已关闭
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 猫酷会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 会员手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 会员卡级信息
     */
    @Field(value = "CardTitle")
    private String cardTitle;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;


    //region 增加场次信息
    /**
     * 预约场次ID
     */
    @Field(value = "SessionID")
    private long sessionID;

    /**
     * 场次时间，示例"10:00 - 11:00"
     */
    @Field(value = "SessionTime")
    private String sessionTime;

    //endregion

    //region 增加 积分扣减信息

    /**
     * 抵扣 使用积分值
     */
    @Field(value = "PayBonus")
    private Integer payBonus;

    /**
     * 记录状态
     * -2： 回退失败
     * -1： 失败
     *  1： 成功
     *  2： 回退成功
     */
    @Field(value = "BonusStatus")
    private int bonusStatus;

    /**
     * 扣减积分 RefID
     */
    @Field(value = "BonusRefID")
    private String bonusRefID;


    @Field(value = "CardTypeID")
    private Integer cardTypeID;

    @Field(value = "CardLevel")
    private int cardLevel;

    /**
     * 是否已享受首月免
     */
    @Field(value = "FirstQueuedOfMonth")
    private boolean firstQueuedOfMonth;
    //endregion


    public boolean isFirstQueuedOfMonth() {
        return firstQueuedOfMonth;
    }

    public void setFirstQueuedOfMonth(boolean firstQueuedOfMonth) {
        this.firstQueuedOfMonth = firstQueuedOfMonth;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public Long getActivityID() {
        return activityID;
    }

    public void setActivityID(Long activityID) {
        this.activityID = activityID;
    }

    public String getActivityTitle() {
        return activityTitle;
    }

    public void setActivityTitle(String activityTitle) {
        this.activityTitle = activityTitle;
    }

    public Long getConfigID() {
        return configID;
    }

    public void setConfigID(Long configID) {
        this.configID = configID;
    }

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    public String getActivityImage() {
        return activityImage;
    }

    public void setActivityImage(String activityImage) {
        this.activityImage = activityImage;
    }

    public Integer getEntryMethodType() {
        return entryMethodType;
    }

    public void setEntryMethodType(Integer entryMethodType) {
        this.entryMethodType = entryMethodType;
    }

    public String getSignNo() {
        return signNo;
    }

    public void setSignNo(String signNo) {
        this.signNo = signNo;
    }

    public LocalDateTime getQueueTime() {
        return queueTime;
    }

    public void setQueueTime(LocalDateTime queueTime) {
        this.queueTime = queueTime;
    }

    public Integer getNumber() {
        return number;
    }

    public void setNumber(Integer number) {
        this.number = number;
    }

    public LocalDateTime getCallTime() {
        return callTime;
    }

    public void setCallTime(LocalDateTime callTime) {
        this.callTime = callTime;
    }

    public int getCallAheadTime() {
        return callAheadTime;
    }

    public void setCallAheadTime(int callAheadTime) {
        this.callAheadTime = callAheadTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public long getSessionID() {
        return sessionID;
    }

    public void setSessionID(long sessionID) {
        this.sessionID = sessionID;
    }

    public String getSessionTime() {
        return sessionTime;
    }

    public void setSessionTime(String sessionTime) {
        this.sessionTime = sessionTime;
    }

    public Integer getPayBonus() {
        return payBonus;
    }

    public void setPayBonus(Integer payBonus) {
        this.payBonus = payBonus;
    }

    public int getBonusStatus() {
        return bonusStatus;
    }

    public void setBonusStatus(int bonusStatus) {
        this.bonusStatus = bonusStatus;
    }

    public String getBonusRefID() {
        return bonusRefID;
    }

    public void setBonusRefID(String bonusRefID) {
        this.bonusRefID = bonusRefID;
    }
}
