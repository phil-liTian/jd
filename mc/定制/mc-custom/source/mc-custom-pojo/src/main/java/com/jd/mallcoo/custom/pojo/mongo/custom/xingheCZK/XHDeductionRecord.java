package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;

@Document(collection = "XHDeductionRecord")
public class XHDeductionRecord extends BaseIDEntity {
    /**
     * 记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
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
    private Double bonus;

    @Field(value = "CouponModels")
    private List<DeductionCouponModel> couponModels;

    /**
     * 数量
     */
    @Field(value = "Count")
    private Integer count;

    /**
     * 抵扣金额
     */
    @Field(value = "DeductionAmount")
    private BigDecimal deductionAmount;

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

    public BigDecimal getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(BigDecimal deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public List<DeductionCouponModel> getCouponModels() {
        return couponModels;
    }

    public void setCouponModels(List<DeductionCouponModel> couponModels) {
        this.couponModels = couponModels;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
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

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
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


    public static class DeductionCouponModel {

        /**
         * 名称
         */
        @Field(value = "Name")
        private String name;

        /**
         * 规则ID
         */
        @Field(value = "RuleID")
        private long ruleID;

        /**
         * 券编码
         */
        @Field(value = "RuleNo")
        private String ruleNo;

        /**
         * 券码
         */
        @Field(value = "VCode")
        private String vCode;

        public String getRuleNo() {
            return ruleNo;
        }

        public void setRuleNo(String ruleNo) {
            this.ruleNo = ruleNo;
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

        public String getvCode() {
            return vCode;
        }

        public void setvCode(String vCode) {
            this.vCode = vCode;
        }

    }
}
