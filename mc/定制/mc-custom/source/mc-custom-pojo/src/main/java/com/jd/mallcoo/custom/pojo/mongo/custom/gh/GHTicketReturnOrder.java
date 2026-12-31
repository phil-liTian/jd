package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 光环 票务预约订单 ，退单
 */
@Document(collection = "GHTicketReturnOrder")
public class GHTicketReturnOrder extends BaseIDEntity {

    /**
     * 业务 退款编号
     */
    @Field(value = "RefundOrderNo")
    private String refundOrderNo;

    /**
     * 购买 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 票务系统 - 购买 订单编号
     */
    @Field(value = "RefOrderNo")
    private String RefOrderNo;

    /**
     * 退单数量
     */
    @Field(value = "Quantity")
    private int quantity;

    /**
     * 退单原因
     */
    @Field(value = "Reason")
    private String reason;

    /**
     * 退单电子票号
     * 多个用英文逗号分隔
     */
    @Field(value = "ETicketNo")
    private String eTicketNo;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    @Field(value = "NickName")
    private String nickName;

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
     * 状态 0失败 1成功
     */
    @Field(value = "Status")
    private int status;


    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getRefOrderNo() {
        return RefOrderNo;
    }

    public void setRefOrderNo(String refOrderNo) {
        RefOrderNo = refOrderNo;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String geteTicketNo() {
        return eTicketNo;
    }

    public void seteTicketNo(String eTicketNo) {
        this.eTicketNo = eTicketNo;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
