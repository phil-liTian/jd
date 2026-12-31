package com.jd.mallcoo.cardvoucher.entity.log;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 统计任务的日志
 */
@Data
@TableName("StatisticsLog")
public class StatisticsLog {

    /**
     * 日志ID
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 卡券ID（本次的最后一个ID）
     */
    @TableField("LastCVIID")
    private long lastCVIID;

    /**
     * 备注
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
    public StatisticsLog() {
        createTime = LocalDateTime.now();
    }
}