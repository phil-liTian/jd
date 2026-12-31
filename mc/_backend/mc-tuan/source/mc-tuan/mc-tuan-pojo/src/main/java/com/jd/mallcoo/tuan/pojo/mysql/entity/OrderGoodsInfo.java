package com.jd.mallcoo.tuan.pojo.mysql.entity;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.util.Map;

/**
 * 订单商品信息
 */
@Data
@TableName(value = "ordergoodsinfo", autoResultMap = true)
public class OrderGoodsInfo {

    /**
     * 主键
     */
    @TableId(value = "ID", type = IdType.AUTO)
    private Long id;

    /**
     * 订单Id
     */
    @TableField(value = "OrderItemId")
    private String orderItemId;

    /**
     * 用户Id
     */
    @TableField(value = "UserId")
    private long userId;

    /**
     * 团购Id
     */
    @TableField(value = "TuanId")
    private long tuanId;

    /**
     * 投放Id
     */
    @TableField(value = "CouponPutId")
    private long couponPutId;

    /**
     * 卡券Id
     */
    @TableField(value = "CouponId")
    private long couponId;

    /**
     * 卡券名称
     */
    @TableField(value = "CouponName")
    private String couponName;

    /**
     * 商场Id
     */
    @TableField(value = "MallId")
    private long mallId;

    @TableField(exist = false)
    private Map<String, Object> extended;
}