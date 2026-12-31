package com.jd.mallcoo.tuan.pojo.mysql.entity;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Data
@TableName(value = "`order`", autoResultMap = true)
public class Order {
    /**
     * 主键
     */
    @TableId(value = "ID", type = IdType.INPUT)
    private String id;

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
     * 买家真实姓名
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
     * 团购Id
     */
    @TableField(value = "TuanId")
    private long tuanId;

    /**
     * 团购名称
     */
    @TableField(value = "TuanName")
    private String tuanName;

    /**
     * 市场价
     */
    @TableField(value = "MarketPrice")
    private BigDecimal marketPrice = BigDecimal.ZERO;

    /**
     * 团购类型
     */
    @TableField(value = "TuanType")
    private Integer tuanType = 0;

    /**
     * 团购大图
     */
    @TableField(value = "TuanBigImage")
    private String tuanBigImage;

    /**
     * 团购小图
     */
    @TableField(value = "TuanSmallImage")
    private String tuanSmallImage;

    /**
     * 团购限购数量
     */
    @TableField(value = "TuanBuyLimit")
    private int tuanBuyLimit;

    /**
     * 团购版本
     */
    @TableField(value = "TuanVersion")
    private int tuanVersion;

    /**
     * 拼单Id
     */
    @TableField(value = "GroupId")
    private long groupId;

    /**
     * 创建时间
     */
    @TableField(value = "CreateTime")
    private LocalDateTime createTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 创建时间戳
     */
    @TableField(value = "CreateTimestamp")
    private long createTimestamp;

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
     * 订单状态
     */
    @TableField(value = "OrderStatus")
    private Integer orderStatus = 0;

    /**
     * 系统退款状态
     */
    @TableField(value = "SystemRefundStatus")
    private Integer systemRefundStatus = 0;

    /**
     * 系统退款单号
     */
    @TableField(value = "SystemRefundOrderId")
    private String systemRefundOrderId;

    /**
     * 资金支付状态
     */
    @TableField(value = "CashPayStatus")
    private Integer cashPayStatus = 0;

    /**
     * 拼单状态
     */
    @TableField(value = "GroupStatus")
    private Integer groupStatus = 0;

    /**
     * 购买商品数量
     */
    @TableField(value = "BuyCount")
    private int buyCount;

    /**
     * 退款商品数量
     */
    @TableField(value = "ReturnCount")
    private int returnCount;

    /**
     * 团购价（单价）
     */
    @TableField(value = "TuanPrice")
    private BigDecimal tuanPrice = BigDecimal.ZERO;

    /**
     * 总价
     */
    @TableField(value = "TotalPrice")
    private BigDecimal totalPrice = BigDecimal.ZERO;

    /**
     * 支付现金
     */
    @TableField(value = "PayCash")
    private BigDecimal payCash = BigDecimal.ZERO;

    /**
     * 券抵扣金额
     */
    @TableField(value = "CouponPrice")
    private BigDecimal couponPrice = BigDecimal.ZERO;

    /**
     * 积分抵扣金额
     */
    @TableField(value = "ScorePrice")
    private BigDecimal scorePrice = BigDecimal.ZERO;

    /**
     * 积分单价
     */
    @TableField(value = "ScoreUnitPrice")
    private BigDecimal scoreUnitPrice = BigDecimal.ZERO;

    /**
     * 拼团价
     */
    @TableField(value = "GroupPrice")
    private BigDecimal groupPrice = BigDecimal.ZERO;

    /**
     * 拼主价
     */
    @TableField(value = "GroupMasterPrice")
    private BigDecimal groupMasterPrice = BigDecimal.ZERO;

    /**
     * 使用的券Id
     */
    @TableField(value = "UsedCouponId")
    private long usedCouponId;

    /**
     * 券状态
     */
    @TableField(value = "CouponStatus")
    private Integer couponStatus = 0;

    /**
     * 积分预约Id
     */
    @TableField(value = "ScoreBookId")
    private String scoreBookId;

    /**
     * 使用的积分
     */
    @TableField(value = "UsedScore")
    private long usedScore;

    /**
     * 积分状态
     */
    @TableField(value = "ScoreStatus")
    private Integer scoreStatus = 0;

    /**
     * 第三方支付单号
     */
    @TableField(value = "PayNumber")
    private String payNumber;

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
     * 支付中心支付单是否已创建
     */
    @TableField(value = "PayOrderCreated")
    private boolean payOrderCreated;

    /**
     * 活动Id
     */
    @TableField(value = "ActivityId")
    private long activityId;

    /**
     * 发券状态
     */
    @TableField(value = "sendCouponStatus")
    private Integer sendCouponStatus = 0;

    /**
     * 营销活动信息
     */
    @TableField(value = "activityInfo")
    private String activityInfo;

    /**
     * 填充团购信息
     */
    public void populateTuanInfo(TuanOffer tuan) {
        this.tuanId = tuan.getId();
        this.tuanName = tuan.getName();
        this.tuanType = tuan.getType();
        this.tuanBigImage = tuan.getBigImage();
        this.tuanSmallImage = tuan.getSmallImage();
        this.tuanPrice = tuan.getPrice();
        this.marketPrice = tuan.getMarketPrice();
        this.tuanBuyLimit = tuan.getBuyLimit();
        this.tuanVersion = tuan.getVersion();
        this.groupPrice = tuan.getGroupPrice();
        this.activityInfo = "";
    }
}