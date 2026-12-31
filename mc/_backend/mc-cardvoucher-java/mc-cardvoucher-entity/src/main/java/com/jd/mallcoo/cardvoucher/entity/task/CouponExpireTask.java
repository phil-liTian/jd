package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 卡券过期任务
 * 对应 C#: Mc.CardVoucher.Entity.CouponExpireTask
 * 数据库: CardVoucher.CouponExpireTask
 */
@Data
@TableName("CouponExpireTask")
public class CouponExpireTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID【已废弃，使用NodeID代替】
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 节点ID【替代MallID】
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 卡券ID
     */
    @TableField("CVIID")
    private long cviiD;

    /**
     * 发券业务ID
     */
    @TableField("PICID")
    private long picid;

    /**
     * 卡券过期时间
     */
    @TableField("OverdueTime")
    private LocalDateTime overdueTime;

    /**
     * 执行次数
     */
    @TableField("ExecuteCount")
    private int executeCount;

    /**
     * 卡券过期时间格式化（格式：yyyyMMdd），用作索引
     */
    @TableField("OverdueTimeFormat")
    private int overdueTimeFormat;

    /**
     * 描述
     */
    @TableField("`Desc`")
    private String desc;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 默认构造函数
     */
    public CouponExpireTask() {
        this.createTime = LocalDateTime.now();
    }
}
