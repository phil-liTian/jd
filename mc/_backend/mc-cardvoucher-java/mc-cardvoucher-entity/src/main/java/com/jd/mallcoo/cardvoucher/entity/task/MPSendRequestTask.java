package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 后台发券调用发券接口请求任务表
 */
@Data
@TableName("MPSendRequestTask")
public class MPSendRequestTask {

    /**
     * 后台发券详情ID
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 组织架构节点Id
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 后台发券模板ID（后台发券任务ID）
     */
    @TableField(MPPutInCouponRule.MPPICRID)
    private long mpPutInCouponRuleID;

    /**
     * 发券接口入参Json字符串
     */
    @TableField("CouponRequestJson")
    private String couponRequestJson;

    /**
     * 发券接口回参Json字符串
     */
    @TableField("CouponResponseJson")
    private String couponResponseJson;

    /**
     * 对应的用户信息集合Json字符串
     */
    @TableField("UserItemListJson")
    private String userItemListJson;

    /**
     * 对应的详细投放信息集合
     */
    @TableField("PICMListJson")
    private String picmListJson;

    /**
     * 是否执行成功（true：成功，false：失败）
     */
    @TableField("IsSuccess")
    private boolean isSuccess;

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

    /**
     * 推送到hangfire中是否失败了（true：失败，false：没失败）
     */
    @TableField("IsHFError")
    private boolean isHFError;

    /**
     * 尝试推送到hangfire中的次数
     */
    @TableField("PushHFCount")
    private int pushHFCount;

    /**
     * 构造函数
     */
    public MPSendRequestTask() {
        this.createTime = LocalDateTime.now();
    }
}
