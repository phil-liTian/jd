package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 卡券用户信息补全任务
 */
@Data
@TableName("CouponUserComplementTask")
public class CouponUserComplementTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID（废弃，使用nodeID）
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 组织架构节点ID
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 卡券ID
     */
    @TableField("CVIID")
    private long cviiD;

    /**
     * 执行次数
     */
    @TableField("ExecuteCount")
    private int executeCount;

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
    public CouponUserComplementTask() {
        this.createTime = LocalDateTime.now();
    }

    public CouponUserComplementTask(long mallID, long cviiD) {
        this.mallID = mallID;
        this.cviiD = cviiD;
    }
}
