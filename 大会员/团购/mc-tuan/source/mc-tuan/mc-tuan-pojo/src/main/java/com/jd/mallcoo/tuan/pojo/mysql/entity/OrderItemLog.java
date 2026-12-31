package com.jd.mallcoo.tuan.pojo.mysql.entity;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 订单日志
 */
@Data
@TableName(value = "orderitemlog", autoResultMap = true)
public class OrderItemLog {

    public OrderItemLog() {
    }

    public OrderItemLog(Order order) {
        this.orderId = order.getId();
        this.version = order.getVersion() + 1;
        generateId();
        this.time = LocalDateTime.now();
    }

    public OrderItemLog(OrderItem orderItem) {
        this.orderId = orderItem.getOrderId();
        this.orderItemId = orderItem.getId();
        this.version = orderItem.getVersion() + 1;
        generateId();
        this.time = LocalDateTime.now();
        this.oldInternalStatus = 0;
        this.newInternalStatus = 0;
    }

    @TableId(value = "ID", type = IdType.INPUT)
    private String id;

    /**
     * 时间
     */
    @TableField(value = "Time")
    private LocalDateTime time = LocalDateTime.of(1,1,1,0,0);

    /**
     * 订单Id
     */
    @TableField(value = "OrderId")
    private String orderId;

    /**
     * 订单详情Id
     */
    @TableField(value = "OrderItemId")
    private String orderItemId;

    /**
     * 修改前状态
     */
    @TableField(value = "OldOrderStatus")
    private Integer oldOrderStatus = 0;

    /**
     * 修改后状态
     */
    @TableField(value = "NewOrderStatus")
    private Integer newOrderStatus = 0;

    /**
     * 修改前资金支付状态
     */
    @TableField(value = "OldCashPayStatus")
    private Integer oldCashPayStatus = 0;

    /**
     * 修改后资金支付状态
     */
    @TableField(value = "NewCashPayStatus")
    private Integer newCashPayStatus = 0;

    /**
     * 修改前退款状态
     */
    @TableField(value = "OldRefundStatus")
    private Integer oldRefundStatus = 0;

    /**
     * 修改后退款状态
     */
    @TableField(value = "NewRefundStatus")
    private Integer newRefundStatus = 0;

    /**
     * 修改前资金退款状态
     */
    @TableField(value = "OldCashRefundStatus")
    private Integer oldCashRefundStatus = 0;

    /**
     * 修改后资金退款状态
     */
    @TableField(value = "NewCashRefundStatus")
    private Integer newCashRefundStatus = 0;

    /**
     * 修改前卡券状态
     */
    @TableField(value = "OldCouponStatus")
    private Integer oldCouponStatus = 0;

    /**
     * 修改后卡券状态
     */
    @TableField(value = "NewCouponStatus")
    private Integer newCouponStatus = 0;

    /**
     * 修改前退款单号
     */
    @TableField(value = "OldRefundOrderId")
    private String oldRefundOrderId;

    /**
     * 修改后退款单号
     */
    @TableField(value = "NewRefundOrderId")
    private String newRefundOrderId;

    /**
     * 修改前第三方支付单号
     */
    @TableField(value = "OldPayNumber")
    private String oldPayNumber;

    /**
     * 修改后第三方支付单号
     */
    @TableField(value = "NewPayNumber")
    private String newPayNumber;

    /**
     * 版本号
     */
    @TableField(value = "Version")
    private int version;

    /**
     * 其他内容
     */
    @TableField(value = "Content")
    private String content;

    /**
     * 修改前拼单状态
     */
    @TableField(value = "OldGroupStatus")
    private Integer oldGroupStatus = 0;

    /**
     * 修改后拼单状态
     */
    @TableField(value = "NewGroupStatus")
    private Integer newGroupStatus = 0;

    /**
     * 修改前积分抵扣状态
     */
    @TableField(value = "OldScoreStatus")
    private Integer oldScoreStatus = 0;

    /**
     * 修改后积分抵扣状态
     */
    @TableField(value = "NewScoreStatus")
    private Integer newScoreStatus = 0;

    /**
     * 数据库中存在，实体不存在
     */
    @TableField(value = "OldInternalStatus")
    private Integer oldInternalStatus = 0;

    @TableField(value = "NewInternalStatus")
    private Integer newInternalStatus = 0;

    public void generateId() {
        if (id != null && !id.isEmpty()) {
            return;
        }
        if (version == 0) {
            throw new IllegalArgumentException("Version");
        }
        if (orderItemId != null && !orderItemId.isEmpty()) {
            id = String.format("%s_%d", orderItemId, version);
        } else if (orderId != null && !orderId.isEmpty()) {
            id = String.format("%s_%d", orderId, version);
        } else {
            throw new IllegalArgumentException("OrderId,OrderItemId");
        }
    }
}