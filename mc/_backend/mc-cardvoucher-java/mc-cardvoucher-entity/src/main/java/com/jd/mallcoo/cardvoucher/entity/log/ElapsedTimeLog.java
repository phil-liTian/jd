package com.jd.mallcoo.cardvoucher.entity.log;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 接口耗时记录日志实体
 */
@Data
@TableName("ElapsedTimeLog")
public class ElapsedTimeLog {

    /**
     * 主键ID
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 标识
     */
    @TableField("TraceID")
    private String traceID;

    /**
     * 关联的唯一ID（券ID、券模板ID等）
     */
    @TableField("RefID")
    private String refID;

    /**
     * 关联类别名（接口名、表名、Job名等）
     */
    @TableField("TypeName")
    private String typeName;

    /**
     * 耗时（单位：毫秒）
     */
    @TableField("Time")
    private long time;

    /**
     * 操作描述
     */
    @TableField("OperatingMsg")
    private String operatingMsg;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 构造函数
     */
    public ElapsedTimeLog() {
        createTime = LocalDateTime.now();
    }
}