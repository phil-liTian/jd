package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import com.jd.mallcoo.mp.pojo.entity.bi.BaseEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 促销订单日志实体
 */
@Data
@Document(collection = "PromotionOrderLog")
public class PromotionOrderLog implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("OrderID")
    private Long orderID;

    @Field("OrderNo")
    private String orderNo;

    @Field("PayCenterOrderID")
    private String payCenterOrderID;

    @Field("PromotionID")
    private Long promotionID;

    @Field("PromotionName")
    private String promotionName;

    @Field("SessionID")
    private Long sessionID;

    @Field("UserID")
    private Long userID;

    @Field("Action")
    private String action;

    @Field("Description")
    private String description;

    @Field("OperateDesc")
    private String operateDesc;

    @Field("CreateTime")
    private LocalDateTime createTime;

    // Explicit getter/setter methods for compatibility
    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getPayCenterOrderID() {
        return payCenterOrderID;
    }

    public void setPayCenterOrderID(String payCenterOrderID) {
        this.payCenterOrderID = payCenterOrderID;
    }

    public String getPayCenterOrderId() {
        return payCenterOrderID;
    }

    public void setPayCenterOrderId(String payCenterOrderID) {
        this.payCenterOrderID = payCenterOrderID;
    }

    public Long getPromotionID() {
        return promotionID;
    }

    public void setPromotionID(Long promotionID) {
        this.promotionID = promotionID;
    }

    public Long getPromotionId() {
        return promotionID;
    }

    public void setPromotionId(Long promotionID) {
        this.promotionID = promotionID;
    }

    public String getPromotionName() {
        return promotionName;
    }

    public void setPromotionName(String promotionName) {
        this.promotionName = promotionName;
    }

    public Long getSessionID() {
        return sessionID;
    }

    public void setSessionID(Long sessionID) {
        this.sessionID = sessionID;
    }

    public Long getSessionId() {
        return sessionID;
    }

    public void setSessionId(Long sessionID) {
        this.sessionID = sessionID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public Long getUserId() {
        return userID;
    }

    public void setUserId(Long userID) {
        this.userID = userID;
    }

    public String getOperateDesc() {
        return operateDesc;
    }

    public void setOperateDesc(String operateDesc) {
        this.operateDesc = operateDesc;
    }
}
