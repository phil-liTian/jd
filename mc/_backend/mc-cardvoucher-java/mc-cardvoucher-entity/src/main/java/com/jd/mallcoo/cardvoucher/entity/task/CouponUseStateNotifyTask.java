package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 卡券 状态变更通知任务
 */
@Data
@TableName("CouponUseStateNotifyTask")
public class CouponUseStateNotifyTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID
     *
     * @deprecated 改用 {@link #nodeID}（组织架构核销方节点ID）
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 核销方节点ID（组织架构）
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 券ID
     */
    @TableField("CVIID")
    private long cviID;

    /**
     * 变更类型
     */
    @TableField("ChangeType")
    private int changeType;

    /**
     * 是否已压入队列（true：已压入，false：待压入）
     */
    @TableField("IsPressIn")
    private boolean isPressIn;

    /**
     * 是否已锁定（true：锁定，false：未锁定）
     * 注：任务执行时，会将此列置为true
     */
    @TableField("IsLock")
    private boolean isLock;

    /**
     * 锁定时间
     */
    @TableField("LockTime")
    private LocalDateTime lockTime;

    /**
     * 任务创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    public CouponUseStateNotifyTask() {
        this.isPressIn = false;
        this.isLock = false;
        this.createTime = LocalDateTime.now();
    }
}
