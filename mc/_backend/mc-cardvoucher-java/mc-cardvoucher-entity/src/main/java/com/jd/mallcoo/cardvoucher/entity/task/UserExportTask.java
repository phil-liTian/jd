package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 用户导出任务表
 */
@Data
@TableName("UserExportTask")
public class UserExportTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 后台用户ID
     */
    @TableField("UID")
    private long uid;

    /**
     * 集团ID【集团层有值】
     * @deprecated 已废弃，不再使用
     */
    @Deprecated
    @TableField("GroupID")
    private long groupID;

    /**
     * 商场ID【商场层有值】
     * @deprecated 已废弃，不再使用
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 发送邮箱地址（新添加 猫管家导出核销明细时添加）
     */
    @TableField("Email")
    private String email;

    /**
     * 导出任务类型
     */
    @TableField("ExportTaskType")
    private int exportTaskType;

    /**
     * 查询条件(JSON字符串)
     */
    @TableField("QueryString")
    private String queryString;

    /**
     * 下载地址
     */
    @TableField("DownloadUrl")
    private String downloadUrl;

    /**
     * 导出状态
     */
    @TableField("Status")
    private int status;

    /**
     * 返回结果（MySQL 保留字，需反引号）
     */
    @TableField("`Desc`")
    private String desc;

    /**
     * 要导出的数据总量（MySQL 保留字，需反引号）
     */
    @TableField("`Count`")
    private long count;

    /**
     * 唯一标识
     */
    @TableField("UniqueID")
    private String uniqueID;

    /**
     * 创建日期
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 开始导出时间
     */
    @TableField("ExportInTime")
    private LocalDateTime exportInTime;

    /**
     * 结束导出时间
     */
    @TableField("ExportEndTime")
    private LocalDateTime exportEndTime;

    /**
     * 定时导出时间（用于在该时间进行导出）
     */
    @TableField("ExportTiming")
    private LocalDateTime exportTiming;

    /**
     * 默认构造函数
     */
    public UserExportTask() {
        this.createTime = LocalDateTime.now();
        this.exportTiming = LocalDateTime.now();
    }
}
