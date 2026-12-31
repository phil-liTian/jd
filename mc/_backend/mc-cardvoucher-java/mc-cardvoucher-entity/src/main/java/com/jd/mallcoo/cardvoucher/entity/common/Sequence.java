package com.jd.mallcoo.cardvoucher.entity.common;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

/**
 * 自增序列表（用于预分配主键ID，如 CardVoucherInfoV2）
 */
@Data
@TableName("Sequence")
public class Sequence {

    /**
     * 主键ID（非自增，使用指定的序列名，如 "CardVoucherInfo"）
     */
    @TableId(value = "Id", type = IdType.INPUT)
    private String id;

    /**
     * 当前值
     */
    @TableField("Value")
    private long value;
}
