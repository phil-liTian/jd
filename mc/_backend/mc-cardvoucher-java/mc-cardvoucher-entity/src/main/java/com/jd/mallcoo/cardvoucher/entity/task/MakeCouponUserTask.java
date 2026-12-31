package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 卡券补全用户信息任务
 */
@Data
@TableName("MakeCouponUserTask")
public class MakeCouponUserTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 卡券ID
     */
    @TableField("CVIID")
    private long cviID;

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
     * 描述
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

    public MakeCouponUserTask() {
        this.isProcess = false;
        this.createTime = LocalDateTime.now();
        this.executeCount = 0;
    }
}
