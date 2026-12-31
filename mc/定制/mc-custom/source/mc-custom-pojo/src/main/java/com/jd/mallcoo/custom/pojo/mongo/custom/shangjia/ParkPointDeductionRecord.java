package com.jd.mallcoo.custom.pojo.mongo.custom.shangjia;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.MemberCardReceiveModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ReceiveAddressModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ReceiveOrderCouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 尚嘉中心 车场积分抵扣记录
 */
@Document(collection = "ParkPointDeductionRecord")
public class ParkPointDeductionRecord extends BaseIDEntity {

    /**
     * 抵扣记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * 车场交易流水号
     */
    @Field(value = "TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;//

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @Field(value = "CardLevel")
    private Integer cardLevel;

    /**
     * 会员卡 主键
     */
    @Field(value = "CardTypeID")
    private Integer cardTypeID;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;//

    /**
     * UID
     */
    @Field(value = "UserID")
    private Long userID;//

    /**
     * 抵扣金额元
     */
    @Field(value = "Amount")
    private Double amount;

    @Field(value = "PlateNo")
    private String plateNo;

    /**
     * 使用 积分
     */
    @Field(value = "Bonus")
    private Double bonus;

    /**
     * -3:回退积分失败
     * -2:扣减积分超时
     * -1:扣减失败
     * 0:未扣减
     * 1:扣减成功
     * 2:回退积分成功
     * 积分扣费状态
     */
    @Field(value = "PointDeductionStatus")
    private Integer pointDeductionStatus;

    /**
     * 积分回滚时间
     */
    @Field(value = "ReturnTime")
    private LocalDateTime returnTime;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog>  logs;


    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public Integer getPointDeductionStatus() {
        return pointDeductionStatus;
    }

    public void setPointDeductionStatus(Integer pointDeductionStatus) {
        this.pointDeductionStatus = pointDeductionStatus;
    }

    public LocalDateTime getReturnTime() {
        return returnTime;
    }

    public void setReturnTime(LocalDateTime returnTime) {
        this.returnTime = returnTime;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }
}
