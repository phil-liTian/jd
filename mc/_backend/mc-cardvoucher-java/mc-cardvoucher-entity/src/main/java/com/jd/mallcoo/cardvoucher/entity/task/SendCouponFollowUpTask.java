package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.LongListTypeHandler;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 发券接口后续流程补全任务
 * 对应 C#: SendCouponFollowUpTask (Mc.CardVoucher.Entity)
 */
@Data
@TableName(value = "SendCouponFollowUpTask", autoResultMap = true)
public class SendCouponFollowUpTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 券ID集合
     */
    @TableField(value = "CouponIDList", typeHandler = LongListTypeHandler.class)
    private List<Long> couponIDList;

    /**
     * 领取平台类型
     */
    @TableField("ChangePlatform")
    private int changePlatform;

    /**
     * 操作渠道
     */
    @TableField("ChangeChannel")
    private int changeChannel;

    /**
     * 变更人ID
     */
    @TableField("ChangePeopleID")
    private long changePeopleID;

    /**
     * 变更人名称
     */
    @TableField("ChangePeople")
    private String changePeople;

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
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    public SendCouponFollowUpTask() {
        this.createTime = LocalDateTime.now();
    }
}
