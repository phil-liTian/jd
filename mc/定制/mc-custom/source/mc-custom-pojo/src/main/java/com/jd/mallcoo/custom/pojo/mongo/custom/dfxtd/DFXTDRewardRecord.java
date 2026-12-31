package com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 奖励发放记录
 */
@Document(collection = "DFXTDRewardRecord")
public class DFXTDRewardRecord extends BaseIDEntity {
    /**
     * 记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * DFXTDInviteRecord.RecordNo
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * DFXTDInviteRecord._id
     * 订单ID
     */
    @Field(value = "OrderID")
    private Long orderID;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 记录类型
     * 1：积分
     * 2：券
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 积分值
     */
    @Field(value = "Bonus")
    private Long bonus;

    /**
     * 券名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 券规则ID
     */
    @Field(value = "RuleID")
    private long ruleID;

    /**
     * 券投放ID
     */
    @Field(value = "PutID")
    private long putID;

    /**
     * 券码
     */
    @Field(value = "VCode")
    private String vCode;

    /**
     * 数量
     */
    @Field(value = "Count")
    private Integer count;

    /**
     * 对应邀新活动ID DFXTDInviteActivity._id
     */
    @Field("ActivityID")
    private long activityID;
    @Field("ActivityNo")
    private String activityNo;
    @Field("ActivityTitle")
    private String activityTitle;

    /**
     * 记录状态
     * -2： 回退失败
     * -1： 失败
     *  1： 成功
     *  2： 回退成功
     */
    @Field(value = "Status")
    private int status;


    /**
     * 奖励积分 ： refID
     * 奖励券 : TraceID
     */
    @Field(value = "RefID")
    private String refID;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog> logs;

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getOrderID() {
        return orderID;
    }

    public void setOrderID(Long orderID) {
        this.orderID = orderID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getBonus() {
        return bonus;
    }

    public void setBonus(Long bonus) {
        this.bonus = bonus;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public long getPutID() {
        return putID;
    }

    public void setPutID(long putID) {
        this.putID = putID;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public long getActivityID() {
        return activityID;
    }

    public void setActivityID(long activityID) {
        this.activityID = activityID;
    }

    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    public String getActivityTitle() {
        return activityTitle;
    }

    public void setActivityTitle(String activityTitle) {
        this.activityTitle = activityTitle;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }
}
