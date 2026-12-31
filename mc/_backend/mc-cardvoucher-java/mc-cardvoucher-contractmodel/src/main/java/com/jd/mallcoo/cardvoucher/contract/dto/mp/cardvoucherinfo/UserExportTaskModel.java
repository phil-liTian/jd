package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import lombok.Data;

import java.time.LocalDateTime;

/**
 * 用户导出任务DTO
 */
@Data
public class UserExportTaskModel {

    /**
     * 主键
     */
    private long id;

    /**
     * 后台用户ID
     */
    private long uid;

    /**
     * 后台用户名
     */
    private String userName;

    /**
     * 发送邮箱地址（新添加 猫管家导出核销明细时添加）
     */
    private String email;

    /**
     * 导出任务类型
     */
    private int exportTaskType;

    /**
     * 导出任务类型描述
     */
    private String exportTaskTypeDesc;

    /**
     * 查询条件(JSON字符串)
     */
    private String queryString;

    /**
     * 下载地址
     */
    private String downloadUrl;

    /**
     * 导出状态
     */
    private int status;

    /**
     * 导出状态描述
     */
    private String statusDesc;

    /**
     * 返回结果
     */
    private String desc;

    /**
     * 要导出的数据总量
     */
    private long count;

    /**
     * 唯一标识
     */
    private String uniqueID;

    /**
     * 创建日期
     */
    private LocalDateTime createTime;

    /**
     * 开始导出时间
     */
    private LocalDateTime exportInTime;

    /**
     * 结束导出时间
     */
    private LocalDateTime exportEndTime;

    /**
     * 定时导出时间（用于在该时间进行导出）
     */
    private LocalDateTime exportTiming;
}