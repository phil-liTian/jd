package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.LongListTypeHandler;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户与业务绑定关系变更表
 */
@Data
@TableName(value = "ShopRelationTask", autoResultMap = true)
public class ShopRelationTask {

    /**
     * 主键
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 券模板ID
     */
    @TableField("CVRID")
    private long cvrid;

    /**
     * 券模板编号
     */
    @TableField("CVRNo")
    private String cvrNo;

    /**
     * 投放ID
     */
    @TableField("PICMID")
    private long picmid;

    /**
     * 第三方ID（投放时传入的一级渠道ID）【删除投放时无值】
*/
    @TableField("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 对应的商户ID集合【删除投放时无值】
     */
    @TableField(value = "ShopIDList", typeHandler = LongListTypeHandler.class)
    private List<Long> shopIDList;

    /**
     * 渠道ID（投放时传入的PutInChannelID）
     */
    @TableField("PutInChannelID")
    private long putInChannelID;

    /**
     * 操作类型（1：删除，2：修改）
     */
    @TableField("OperateType")
    private int operateType;

    /**
     * 1：待执行，2：执行成功，3：执行失败
     */
    @TableField("TaskStatus")
    private int taskStatus;

    /**
     * 执行次数
     */
    @TableField("`Count`")
    private int count;

    /**
     * 备注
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