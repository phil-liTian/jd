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
 * 领券通知 任务
 */
@Data
@TableName(value = "SendCouponNoticeTask", autoResultMap = true)
public class SendCouponNoticeTask {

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
     * 操作渠道
     */
    @TableField("ChangeChannel")
    private int changeChannel;

    /**
     * 卡券ID集合
     * 一条用单券发放配置，多条用多券发放配置
     */
    @TableField(value = "CVIList", typeHandler = LongListTypeHandler.class)
    private List<Long> cviList;

    /**
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 执行次数
     */
    @TableField("ExecuteCount")
    private int executeCount;

    /**
     * 是否已处理（true：已处理）
     */
    @TableField("IsProcess")
    private boolean isProcess;

    /**
     * 请求描述
     */
    @TableField("Request")
    private String request;

    /**
     * 响应描述
     */
    @TableField("Response")
    private String response;

    /**
     * 是否已被锁住
     */
    @TableField("IsLock")
    private boolean isLock;

    /**
     * 被锁住的时间
     */
    @TableField("LockTime")
    private LocalDateTime lockTime;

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
     * 构造函数
     */
    public SendCouponNoticeTask() {
        executeCount = 0;
        isProcess = false;
        isLock = false;
        var nowTime = LocalDateTime.now();
        createTime = nowTime;
        updateTime = nowTime;
    }

    public boolean getIsProcess() {
        return this.isProcess;
    }

    public void setIsProcess(boolean process) {
        this.isProcess = process;
    }

    public boolean getIsLock() {
        return this.isLock;
    }

    public void setIsLock(boolean lock) {
        this.isLock = lock;
    }
}
