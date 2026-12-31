package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券状态变更通知开放平台失败任务
 */
@Data
@TableName("SendOpenApiFailTask")
public class SendOpenApiFailTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 组织节点ID
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 通道类别
     */
    @TableField("Priority")
    private int priority;

    /**
     * 通知 code
     */
    @TableField("NotifyCode")
    private String notifyCode;

    /**
     * 业务数据（json字符串）
     */
    @TableField("BizData")
    private String bizData;

    /**
     * 任务执行次数
     */
    @TableField("`Count`")
    private int count;

    /**
     * 任务执行描述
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
}
