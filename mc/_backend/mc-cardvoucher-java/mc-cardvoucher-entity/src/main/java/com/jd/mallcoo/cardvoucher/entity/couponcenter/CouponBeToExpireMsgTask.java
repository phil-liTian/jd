package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券即将过期消息通知任务表
 */
@Data
@TableName("CouponBeToExpireMsgTask")
public class CouponBeToExpireMsgTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID（废弃，使用nodeID）
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 组织架构节点ID
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 时间天标识，例：20220314
     */
    @TableField("Day")
    private int day;

    /**
     * 关联ID，用于查数据源
     */
    @TableField("RefID")
    private String refID;

    /**
     * 是否处理成功
     */
    @TableField("IsSuccess")
    private Boolean isSuccess;

    /**
     * 发送时间
     */
    @TableField("SendTime")
    private LocalDateTime sendTime;

    /**
     * 请求入参(Json)
     */
    @TableField("Params")
    private String params;

    /**
     * 执行描述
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
}
