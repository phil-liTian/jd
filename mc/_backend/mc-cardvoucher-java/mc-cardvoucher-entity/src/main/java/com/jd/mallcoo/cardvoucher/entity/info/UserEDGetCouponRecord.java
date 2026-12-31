package com.jd.mallcoo.cardvoucher.entity.info;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 每人每日领取记录
 */
@Data
@Accessors(chain = true)
@TableName("UserEDGetCouponRecord")
public class UserEDGetCouponRecord {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID【已废弃，统计按PICMID】
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 用户ID
     */
    @TableField("UID")
    private long uid;

    /**
     * 投放ID
     */
    @TableField("PICMID")
    private long picmID;

    /**
     * 领取数量
     */
    @TableField("`Count`")
    private int count;

    /**
     * 领取日期
     */
    @TableField("GetTimeCount")
    private long getTimeCount;
}
