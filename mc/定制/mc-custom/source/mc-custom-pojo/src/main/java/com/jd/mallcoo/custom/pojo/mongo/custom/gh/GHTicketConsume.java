package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 天环 票务预约 核销
 */
@Document(collection = "GHTicketConsume")
public class GHTicketConsume extends BaseIDEntity {
    /**
     * 核销记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 票务系统 - 订单编号
     */
    @Field(value = "RefOrderNo")
    private String RefOrderNo;

    /**
     * 本次核销数量
     */
    @Field(value = "Quantity")
    private int quantity;

    /**
     * 本次核销电子票号集合，个数与核销数一致
     */
    @Field(value = "ETickets")
    private List<String> eTickets;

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

    public List<String> geteTickets() {
        return eTickets;
    }

    public void seteTickets(List<String> eTickets) {
        this.eTickets = eTickets;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }
}
