package com.jd.mallcoo.cardvoucher.entity.basic;


import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.LongListTypeHandler;
import com.jd.mallcoo.cardvoucher.enums.Basic.ChannelType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 投放渠道实体（对应数据库表 UseChannel）
 */
@Data
@TableName(value = "UseChannel", autoResultMap = true)
public class UseChannel {

    /**
     * 渠道ID（数据库自增主键）
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 渠道名称
     */
    @TableField("Name")
    private String name;

    /**
     * 枚举对应值（系统中唯一，对应 CouponChangeChannelV2 等枚举数字值，如 18）
     */
    @TableField("ChannelEnumValue")
    private int channelEnumValue;

    /**
     * 渠道类型：1=标准(Standard)，2=定制(Custom)
     */
    @TableField("ChannelType")
    private int channelType;

    /**
     * 商场ID集合【ChannelType == Custom 时此列有效】（已废弃，保留兼容，新数据使用 NodeIDList）
     */
    @Deprecated
    @TableField(value = "MallIDList", typeHandler = LongListTypeHandler.class)
    private List<Long> mallIDList;

    /**
     * 组织架构节点ID集合【ChannelType == Custom 时此列有效】
     */
    @TableField(value = "NodeIDList", typeHandler = LongListTypeHandler.class)
    private List<Long> nodeIDList;

    /**
     * 描述
     */
    @TableField("`Desc`")
    private String desc;

    /**
     * 创建人ID
     */
    @TableField("CreateID")
    private long createID;

    /**
     * 创建人名称
     */
    @TableField("CreateName")
    private String createName;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @TableField("UpdateID")
    private long updateID;

    /**
     * 最后修改人名称
     */
    @TableField("UpdateName")
    private String updateName;

    /**
     * 最后修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    public UseChannel() {
    }

    public UseChannel(long id, String name) {
        this.id = id;
        this.name = name;
    }
}
