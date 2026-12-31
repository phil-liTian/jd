package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券即将过期时间记录表
 * 记录需要做即将过期推送的券
 */
@Data
@TableName("CouponBeToExpireTimeRecord")
public class CouponBeToExpireTimeRecord {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 券ID
     */
    @TableField("CouponID")
    private long couponID;

    /**
     * 推送时间（应该要做推送的时间）
     */
    @TableField("SendTime")
    private LocalDateTime sendTime;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;
}