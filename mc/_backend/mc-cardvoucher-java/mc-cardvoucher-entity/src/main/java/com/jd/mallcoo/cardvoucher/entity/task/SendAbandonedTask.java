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
 * 已发券删除任务（用于猫酷券全部成功情况下的部分成功的废弃任务）
 */
@Data
@TableName(value = "SendAbandonedTask", autoResultMap = true)
public class SendAbandonedTask {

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
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;
}
