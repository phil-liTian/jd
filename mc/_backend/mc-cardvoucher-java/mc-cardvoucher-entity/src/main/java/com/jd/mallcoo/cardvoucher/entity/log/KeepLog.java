package com.jd.mallcoo.cardvoucher.entity.log;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 卡券数据切割留存日志
 */
@Data
@TableName("KeepLog")
public class KeepLog {

    /**
     * 日志ID
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 流程追踪ID
     */
    @TableField("TraceID")
    private String traceID;

    /**
     * 表名
     */
    @TableField("TableName")
    private String tableName;

    /**
     * 操作的数据量
     */
    @TableField("OperationCount")
    private int operationCount;

    /**
     * 描述
     */
    @TableField("`Desc`")
    private String desc;

    /**
     * 操作时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 构造函数
     */
    public KeepLog() {
        createTime = LocalDateTime.now();
    }
}