package com.jd.mallcoo.cardvoucher.entity.basic;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import com.jd.mallcoo.cardvoucher.entity.typehandler.LongListTypeHandler;
import com.jd.mallcoo.cardvoucher.enums.Basic.ChannelType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 投放渠道实体
 */
@Data
@TableName(value = "PutInChannel", autoResultMap = true)
public class PutInChannel {

    /**
     * 投放渠道ID常量
     */
    public static final String PICID = "PICID";

    /**
     * 投放渠道ID
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 渠道编号
     */
    @TableField("ChannelNo")
    private String channelNo;

    /**
     * 渠道名称
     */
    @TableField("Name")
    private String name;

    /**
     * 枚举渠道值
     */
    @TableField("ChannelEnumValue")
    private int channelEnumValue;

    /**
     * 渠道类型
     */
    @Schema(description = "渠道类型：1=标准(Standard)，2=定制(Custom)", example = "1")
    @TableField("ChannelType")
    private int channelType;

    /**
     * 商场ID集合【ChannelType == Custom 时此列有效】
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

    /**
     * 状态
     */
    @TableField("State")
    private int state;

    public PutInChannel() {
    }

    public PutInChannel(long id, String name) {
        this.id = id;
        this.name = name;
    }
}