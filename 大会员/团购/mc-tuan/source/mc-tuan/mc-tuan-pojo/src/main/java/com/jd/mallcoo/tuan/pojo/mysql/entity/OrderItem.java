package com.jd.mallcoo.tuan.pojo.mysql.entity;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 订单详情
 */
@Data
@TableName(value = "orderitem", autoResultMap = true)
public class OrderItem {

    /**
     * 主键
     */
    @TableId(value = "ID", type = IdType.INPUT)
    private String id;

    /**
     * 订单号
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
     * 可退款时间
     */
    @TableField(value = "RefundAvailableTime")
    private LocalDateTime refundAvailableTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 订单详情排序
     */
    @TableField(value = "Sort")
    private int sort;

    /**
     * 退款单号
     */
    @TableField(value = "RefundOrderId")
    private String refundOrderId;

    /**
     * 团购Id
     */
    @TableField(value = "TuanId")
    private long tuanId;

    /**
     * 团购版本
     */
    @TableField(value = "TuanVersion")
    private int tuanVersion = 0;

    /**
     * 团购名称
     */
    @TableField(value = "TuanName")
    private String tuanName;

    /**
     * 是否可退款
     */
    @TableField(value = "CanRefund")
    private boolean canRefund;

    /**
     * 订单详情现金
     */
    @TableField(value = "ItemCash")
    private BigDecimal itemCash = BigDecimal.ZERO;

    /**
     * 订单详情积分
     */
    @TableField(value = "ItemScore")
    private BigDecimal itemScore = BigDecimal.ZERO;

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
     * 昵称
     */
    @TableField(value = "NickName")
    private String nickName;

    /**
     * 买家手机
     */
    @TableField(value = "UserMobile")
    private String userMobile;

    /**
     * 订单状态
     */
    @TableField(value = "OrderStatus")
    private Integer orderStatus = 0;

    /**
     * 订单退款状态
     */
    @TableField(value = "RefundStatus")
    private Integer refundStatus = 0;

    /**
     * 资金支付状态
     */
    @TableField(value = "CashPayStatus")
    private Integer cashPayStatus = 0;

    /**
     * 资金退款状态
     */
    @TableField(value = "CashRefundStatus")
    private Integer cashRefundStatus = 0;

    /**
     * 卡券状态
     */
    @TableField(value = "CouponStatus")
    private Integer couponStatus = 0;

    /**
     * 积分使用状态
     */
    @TableField(value = "ScoreStatus")
    private Integer scoreStatus = 0;

    /**
     * 创建时间
     */
    @TableField(value = "CreateTime")
    private LocalDateTime createTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 用户取消时间
     */
    @TableField(value = "UserCancelTime")
    private LocalDateTime userCancelTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 过期时间
     */
    @TableField(value = "ExpireTime")
    private LocalDateTime expireTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 支付时间
     */
    @TableField(value = "PayTime")
    private LocalDateTime payTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 退款时间
     */
    @TableField(value = "RefundTime")
    private LocalDateTime refundTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 发货时间
     */
    @TableField(value = "DeliveryTime")
    private LocalDateTime deliveryTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 版本号
     */
    @TableField(value = "Version")
    private int version;

    /**
     * 数据源
     */
    @TableField(value = "DataSource")
    private Integer dataSource = 0;

    /**
     * 填充团购信息
     */
    public void populateTuanInfo(TuanOffer tuan) {
        this.tuanId = tuan.getId();
        this.canRefund = tuan.getCanRefund();
        this.tuanName = tuan.getName();
        this.tuanVersion = tuan.getVersion();
    }

    /**
     * 填充订单信息
     */
    public void populateOrderInfo(Order order) {
        this.orderId = order.getId();
        this.payChannel = order.getPayChannel();
        this.mallId = order.getMallId();
        this.userId = order.getUserId();
        this.userName = order.getUserName();
        this.userMobile = order.getUserMobile();
        this.dataSource = order.getDataSource();
        this.nickName = order.getNickName();
        this.createTime = order.getCreateTime();
        this.expireTime = order.getExpireTime();
    }

    /**
     * 生成ID
     */
    public void generateId() {
        this.id = orderId + sort;
    }
}