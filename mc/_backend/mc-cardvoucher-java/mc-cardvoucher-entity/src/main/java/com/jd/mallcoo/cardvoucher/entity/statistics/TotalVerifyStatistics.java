package com.jd.mallcoo.cardvoucher.entity.statistics;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

/**
 * 累计核销统计实体
 */
@Data
@TableName("TotalVerifyStatistics")
@Deprecated
public class TotalVerifyStatistics {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 商户ID
     */
    @TableField("ShopID")
    private long shopID;

    /**
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 核销数量
     */
    @TableField("`Count`")
    private long count;
}