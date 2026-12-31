package com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "HJLeaseOrderTask")
public class HJLeaseOrderTask extends BaseIDEntity {

    /**
     * 订单编号（Order.OrderNo）
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 订单状态 订单状态 0，开锁失败 1，使用中 2，已归还  3，开锁中  9，异常订单
     */
    @Field("TaskStatus")
    private int taskStatus;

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
}
