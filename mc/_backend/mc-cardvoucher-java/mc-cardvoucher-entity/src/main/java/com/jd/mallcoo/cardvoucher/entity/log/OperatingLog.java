package com.jd.mallcoo.cardvoucher.entity.log;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JsonTypeHandler;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 操作日志实体
 */
@Data
@TableName(value = "OperatingLog", autoResultMap = true)
public class OperatingLog {

    /**
     * 日志ID
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID（废弃）
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 集团ID（废弃）
     */
    @Deprecated
    @TableField("GroupID")
    private long groupID;

    /**
     * 日志类型
     */
    @TableField("Type")
    private int type;

    /**
     * 查询标识
     */
    @TableField("SearchID")
    private String searchID;

    /**
     * 操作说明
     */
    @TableField("OperatingDesc")
    private String operatingDesc;

    /**
     * 表名
     */
    @TableField("TableName")
    private String tableName;

    /**
     * 操作之前的内容(存储实体)
     */
    @TableField("ContentBefore")
    private String contentBefore;

    /**
     * 操作之后的内容(存储实体)
     */
    @TableField("ContentAfter")
    private String contentAfter;

    /**
     * 操作人ID
     */
    @TableField("OperatingID")
    private long operatingID;

    /**
     * 操作人姓名
     */
    @TableField("OperatingName")
    private String operatingName;

    /**
     * 操作时间
     */
    @TableField("OperatingTime")
    private LocalDateTime operatingTime;

    /**
     * 系统报错信息
     */
    @TableField("SysErrorMsg")
    private String sysErrorMsg;

    /**
     * 默认构造函数
     */
    public OperatingLog() {
        operatingTime = LocalDateTime.now();
    }
}