package com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "HJLeaseOrderMsgTask")
public class HJLeaseOrderMsgTask extends BaseIDEntity {

    /**
     * 订单编号（Order.OrderNo）
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 订单状态 订单状态 0，待发送 1，已完结 2，发送完成(不再处理定时发送)
     */
    @Field("TaskStatus")
    private int taskStatus;

    /**
     * 任务时间
     * 24小时
     * 72小时
     */
    @Field("TaskTime")
    private LocalDateTime taskTime;

    /**
     * 执行次数
     */
    @Field("Count")
    private int count;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public int getTaskStatus() {
        return taskStatus;
    }

    public void setTaskStatus(int taskStatus) {
        this.taskStatus = taskStatus;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public LocalDateTime getTaskTime() {
        return taskTime;
    }

    public void setTaskTime(LocalDateTime taskTime) {
        this.taskTime = taskTime;
    }
}
