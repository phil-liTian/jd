package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 星河 提货卡订单 发放奖励任务
 */
@Document(collection = "XHOrderRewardSendTask")
public class XHOrderRewardSendTask extends BaseIDEntity {

    /**
     * 用户ID
     */
    @Field("UserID")
    private long userId;

    /**
     * 订单ID（Order._id）
     */
    @Field("OrderID")
    private long orderId;

    @Field("OrderNo")
    private String orderNo;

    /**
     * 任务状态（TaskStatus枚举）
     *     Waiting(1, "待执行"),
     *
     *     Executing(2, "执行中"),
     *
     *     Success(3, "执行成功"),
     *
     *     Fail(4, "执行失败");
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

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getOrderId() {
        return orderId;
    }

    public void setOrderId(long orderId) {
        this.orderId = orderId;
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
