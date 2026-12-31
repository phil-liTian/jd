package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 后台发券任务发券结束后给对应用户推送消息通知任务表
 */
@Data
@TableName("MpSendUserMsgTask")
public class MpSendUserMsgTask {

    /**
     * 后台发券详情ID
     */
    @TableId(type = IdType.AUTO)
    private long id;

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
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 用户手机号
     */
    @TableField("Mobile")
    private String mobile;

    /**
     * 发放成功的券数量
     */
    @TableField("SuccessCount")
    private int successCount;

    /**
     * 任务状态 TaskStatusEnum
     */
    @TableField("TaskStatus")
    private int taskStatus;

    /**
     * 任务执行次数
     */
    @TableField("`Count`")
    private int count;

    /**
     * 备注
     */
    @TableField("`Desc`")
    private String desc;

    /**
     * 任务下次执行时间
     */
    @TableField("ExecTime")
    private LocalDateTime execTime;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;
}
