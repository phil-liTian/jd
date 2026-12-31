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
 * 券变更（核销/核销回滚/作废）后续流程补全任务
 * 对应 C#: Mc.CardVoucher.Entity.ChangeCouponFollowUpTask
 * 数据库: CardVoucher.ChangeCouponFollowUpTask
 */
@Data
@TableName(value = "ChangeCouponFollowUpTask", autoResultMap = true)
public class ChangeCouponFollowUpTask {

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
     * 操作平台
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
     * 变更类型
     */
    @TableField("ChangeType")
    private int changeType;

    /**
     * 核销方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @TableField("NodeType")
    private int nodeType;

    /**
     * 核销方节点ID
     */
    @TableField("NodeID")
    private long nodeId;

    /**
     * 核销方节点名
     */
    @TableField("NodeName")
    private String nodeName;

    /**
     * 是否已压入队列（true：已压入，false：待压入）
     */
    @TableField("IsPressIn")
    private boolean isPressIn;

    /**
     * 是否已锁定（true：锁定，false：未锁定）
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
     * 构造函数
     */
    public ChangeCouponFollowUpTask() {
        this.createTime = LocalDateTime.now();
    }
}
