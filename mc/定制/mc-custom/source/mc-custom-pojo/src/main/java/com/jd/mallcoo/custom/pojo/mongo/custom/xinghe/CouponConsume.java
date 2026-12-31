package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-06-11
 * 星河核销券积分
 */
@Document(collection = "XingHeCouponConsume")
public class CouponConsume extends BaseIDEntity {
    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;

    /**
     * 券码
     */
    @Field(value = "VCode")
    private String vCode;
    /**
     * refId
     */
    @Field(value = "RefID")
    private String refId;
    /**
     * 金额
     */
    @Field(value = "Amount")
    private double amount;
    /**
     * 核销时间
     */
    @Field(value = "OperatorTime")
    private LocalDateTime operatorTime ;
    /**
     * 核销商户名称
     */
    @Field(value = "OperatorShopName")
    private String operatorShopName ;
    /**
     * 核销商户ID
     */
    @Field(value = "OperatorShopID")
    private long operatorShopId ;
    /**
     *备注
     */
    @Field(value = "Remarks")
    private String remarks;

    /**
     * 状态
     * 0：初始化
     * 1：获取金额成功
     * 2:获取金额失败
     * 3:调用消费积分成功
     * 4：调用消费积分失败
     * 5:待执行
     * 6:正在执行
     */
    @Field(value = "Status")
    private int status;

    /**
     * 交易iD
     */
    @Field(value = "TradeID")
    private String tradeId;

    //region  撤销核销
    /**
     * 撤销核销时间
     */
    @Field("UseCancelTime")
    private LocalDateTime useCancelTime ;

    /**
     * 0：未退款
     * 1:准备退款
     * 2:退款成功
     * 3:退款失败
     */
    @Field(value = "ReturnStatus")
    private int returnStatus;

    /**
     *退款备注
     */
    @Field(value = "ReturnRemarks")
    private String returnRemarks;
    //endregion
    /**
     * 执行时间
     */
     @Field("ExecuteTime")
     private  LocalDateTime executeTime;

    public LocalDateTime getExecuteTime() {
        return executeTime;
    }

    public void setExecuteTime(LocalDateTime executeTime) {
        this.executeTime = executeTime;
    }

    public LocalDateTime getUseCancelTime() {
        return useCancelTime;
    }

    public void setUseCancelTime(LocalDateTime useCancelTime) {
        this.useCancelTime = useCancelTime;
    }

    public int getReturnStatus() {
        return returnStatus;
    }

    public void setReturnStatus(int returnStatus) {
        this.returnStatus = returnStatus;
    }

    public String getReturnRemarks() {
        return returnRemarks;
    }

    public void setReturnRemarks(String returnRemarks) {
        this.returnRemarks = returnRemarks;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public LocalDateTime getOperatorTime() {
        return operatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        this.operatorTime = operatorTime;
    }

    public String getOperatorShopName() {
        return operatorShopName;
    }

    public void setOperatorShopName(String operatorShopName) {
        this.operatorShopName = operatorShopName;
    }

    public long getOperatorShopId() {
        return operatorShopId;
    }

    public void setOperatorShopId(long operatorShopId) {
        this.operatorShopId = operatorShopId;
    }
}
