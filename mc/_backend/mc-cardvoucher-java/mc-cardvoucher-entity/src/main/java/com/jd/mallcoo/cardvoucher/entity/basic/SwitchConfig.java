package com.jd.mallcoo.cardvoucher.entity.basic;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 开关配置表
 */
@Data
@TableName("SwitchConfig")
public class SwitchConfig {

    /**
     * 主键ID
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 开关名（用来区分不同的开关）
     */
    @TableField("TypeName")
    private String typeName;

    /**
     * 开关状态
     */
    @TableField("SwitchState")
    private String switchState;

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
     * 修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;
}