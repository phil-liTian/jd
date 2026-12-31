package com.jd.mallcoo.tuan.pojo.mysql.entity;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 退款单详情
 */
@Data
@TableName(value = "refundorderitem", autoResultMap = true)
public class RefundOrderItem {

    /**
     * 主键ID
     */
    @TableId(value = "ID", type = IdType.AUTO)
    private Long id;

    /**
     * 订单详情Id
     */
    @TableField(value = "OrderItemId")
    private String orderItemId;

    /**
     * 退款单Id
     */
    @TableField(value = "RefundOrderId")
    private String refundOrderId;

    /**
     * 创建时间
     */
    @TableField(value = "CreateTime")
    private LocalDateTime createTime = LocalDateTime.of(1,1,1,0,0);

    /**
     * 商场Id
     */
    @TableField(value = "MallId")
    private long mallId;
}