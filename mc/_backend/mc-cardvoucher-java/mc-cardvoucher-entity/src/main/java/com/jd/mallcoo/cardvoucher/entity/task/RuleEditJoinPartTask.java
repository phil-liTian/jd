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
 * 券模板变更适用商场任务
 */
@Data
@TableName(value = "RuleEditJoinPartTask", autoResultMap = true)
public class RuleEditJoinPartTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID【集团券有值】
     */
    @TableField("GroupID")
    private long groupID;

    /**
     * 当前券模板ID
     */
    @TableField("CVRID")
    private long cvrID;

    /**
     * 要修改的券模板ID集合
     */
    @TableField(value = "UpdateCVRIDList", typeHandler = LongListTypeHandler.class)
    private List<Long> updateCvrIDList;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;
}
