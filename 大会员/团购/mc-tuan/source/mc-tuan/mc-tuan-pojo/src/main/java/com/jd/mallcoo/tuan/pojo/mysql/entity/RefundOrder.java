package com.jd.mallcoo.tuan.pojo.mysql.entity;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 退款单
 */
@Data
@TableName(value = "refundorder", autoResultMap = true)
public class RefundOrder {

    /**
     * 主键
     */
    @TableId(value = "ID", type = IdType.INPUT)
    private String id;
    /**
     * 订单号(支付单号)
     */
    @TableField(value = "OrderId")
    private String orderId;

    /**
     * 第三方支付单号
     */
    @TableField(value = "OrderPayNumber")
    private String orderPayNumber;

    /**
     * 支付渠道
     */
    @TableField(value = "PayChannel")
    private int payChannel;

    /**
     * 第三方退款单号/支付中心退款单号
     */
    @TableField(value = "RefundNumber")
    private String refundNumber;

    /**
     * 退款现金
     */
    @TableField(value = "Cash")
    private BigDecimal cash = BigDecimal.ZERO;

    /**
     * 退回积分
     */
    @TableField(value = "Score")
    private BigDecimal score = BigDecimal.ZERO;

    /**
     * 退款类型
     */
    @TableField(value = "RefundType")
    private Integer refundType = 0;

    /**
     * 商场Id
     */
    @TableField(value = "MallId")
    private long mallId;

    /**
     * 买家Id
     */
    @TableField(value = "UserId")
    private long userId;

    /**
     * 买家名
     */
    @TableField(value = "UserName")
    private String userName;

    /**
     * 买家手机
     */
    @TableField(value = "UserMobile")
    private String userMobile;

    /**
     * 买家昵称
     */
    @TableField(value = "NickName")
    private String nickName;

    /**
     * 团购Id
     */
    @TableField(value = "TuanId")
    private long tuanId;

    /**
     * 团购名字
     */
    @TableField(value = "TuanName")
    private String tuanName;

    /**
     * 团购类型
     */
    @TableField(value = "TuanType")
    private Integer tuanType = 0;

    /**
     * 退款目标
     */
    @TableField(value = "RefundTarget")
    private Integer refundTarget = 0;

    /**
     * 订单退款状态
     */
    @TableField(value = "RefundStatus")
    private Integer refundStatus = 0;

    /**
     * 订单内部退款状态
     */
    @TableField(value = "InternalRefundStatus")
    private Integer internalRefundStatus = 0;

    /**
     * 资金退款状态
     */
    @TableField(value = "CashRefundStatus")
    private Integer cashRefundStatus = 0;

    /**
     * 积分退还状态
     */
    @TableField(value = "ScoreRefundStatus")
    private Integer scoreRefundStatus = 0;

    /**
     * 审核用户
     */
    @TableField(value = "AuditUser")
    private String auditUser;

    /**
     * 审核备注
     */
    @TableField(value = "AuditRemark")
    private String auditRemark;

    /**
     * 审核时间/退款提交时间
     */
    @TableField(value = "AuditTime")
    private LocalDateTime auditTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 创建时间
     */
    @TableField(value = "CreateTime")
    private LocalDateTime createTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 退款原因
     */
    @TableField(value = "RefundReason")
    private String refundReason;

    /**
     * 退款时间
     */
    @TableField(value = "RefundTime")
    private LocalDateTime refundTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 申请时间
     */
    @TableField(value = "ApplyTime")
    private LocalDateTime applyTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 用户取消时间
     */
    @TableField(value = "UserCancelTime")
    private LocalDateTime userCancelTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 退款流程
     */
    @TableField(value = "RefundFlow")
    private Integer refundFlow = 0;

    /**
     * 手动退款时间
     */
    @TableField(value = "ManualRefundTime")
    private LocalDateTime manualRefundTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 退款备注
     */
    @TableField(value = "RefundRemark")
    private String refundRemark;

    /**
     * 手动退款渠道
     */
    @TableField(value = "ManualRefundChannel")
    private String manualRefundChannel;

    /**
     * 审核用户Id
     */
    @TableField(value = "AuditUserId")
    private long auditUserId;

    /**
     * 版本号
     */
    @TableField(value = "Version")
    private int version;

    public void populateOrderInfo(Order order) {
        if (order == null)
            return;
        this.orderId = order.getId();
        this.payChannel = order.getPayChannel();
        this.orderPayNumber = order.getPayNumber();
        this.mallId = order.getMallId();
        this.userId = order.getUserId();
        this.userName = order.getUserName();
        this.nickName = order.getNickName();
        this.userMobile = order.getUserMobile();
        this.tuanId = order.getTuanId();
        this.tuanName = order.getTuanName();
        this.tuanType = order.getTuanType();
    }
}