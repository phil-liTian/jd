package com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;

@Document(collection = "HJLeaseDeductionRecord")
public class HJLeaseDeductionRecord extends BaseIDEntity {

    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;
//
//    /**
//     * 订单ID
//     */
//    @Field(value = "OrderID")
//    private Long orderID;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 记录类型
     * 1：积分
     * 2：会员权益
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 积分值
     */
    @Field(value = "DeductionBonus")
    private Double deductionBonus;

    /**
     * 抵扣金额
     */
    @Field(value = "DeductionAmount")
    private BigDecimal deductionAmount;


    /**
     * 当前卡级 服务费抵扣金额
     */
    @Field(value = "Amount")
    private BigDecimal amount;

    /**
     * 当前卡级 服务费抵扣 时长
     */
    @Field(value = "TimeMinute")
    private Integer timeMinute;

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
     * 日志
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog> logs;

    @Field(value = "RefID")
    private String refID;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

//    public Long getOrderID() {
//        return orderID;
//    }
//
//    public void setOrderID(Long orderID) {
//        this.orderID = orderID;
//    }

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

    public Double getDeductionBonus() {
        return deductionBonus;
    }

    public void setDeductionBonus(Double deductionBonus) {
        this.deductionBonus = deductionBonus;
    }

    public BigDecimal getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(BigDecimal deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Integer getTimeMinute() {
        return timeMinute;
    }

    public void setTimeMinute(Integer timeMinute) {
        this.timeMinute = timeMinute;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }
}
